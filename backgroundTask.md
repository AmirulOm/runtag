# Background Task: Processing RunTag.ai Photos

This document describes the background photo-processing pipeline used by RunTag.ai.  
The goal is to offload heavy image and AI work from HTTP requests while keeping the database and search indexes consistent.

---

## When the Background Task Runs

- Photographers upload images directly to S3 using pre-signed URLs (see `runtag.md` → Image Batch Processing).
- After upload, the frontend calls a backend endpoint to **register** photos, passing:
  - `eventId`
  - `photographerId`
  - S3 `storage_key` / original file details
- The backend:
  - Creates `photos` records with:
    - `processing_status = 'pending'`
    - `faces_detected_count = 0`
    - `bibs_detected_count = 0`
  - Enqueues a **message to the queue** for each new photo (containing `photoId`, `eventId`, `storage_key`, etc.).
- A `.NET 9` `BackgroundService` (hosted service) **only listens to the queue** and processes messages as they arrive; it does *not* poll the `photos` table for pending work.

---

## Responsibilities of the Background Service

1. **Job Acquisition**
   - Subscribes to the message queue (e.g., SQS, RabbitMQ, Service Bus, etc.).
   - When a message arrives:
     - Parses payload (e.g., `photoId`, `eventId`, `storage_key`).
     - Loads the corresponding `photos` row by `photoId`.
     - Sets `processing_status = 'in_progress'` to avoid duplicate concurrent processing of the same photo.

2. **Image Retrieval**
   - Uses the `storage_key` field in `photos` to:
     - Download the original image from S3, or
     - Access it via a secure, internal URL.

3. **Image Validation**
   - Validates that the file is a supported image:
     - Checks MIME type and file extension.
     - Attempts to load the image using an image library (e.g., `ImageSharp`).
   - If invalid:
     - Sets `processing_status = 'failed'`.
     - Logs a detailed error for later review.

4. **Image Resizing / Derivatives**
   - Generates multiple sizes for different use cases, for example:
     - Thumbnail (small, for grids/search results).
     - Medium (standard web display).
     - Large/processed (for face crops/optimized delivery).
   - Uploads derived images back to S3.
   - Updates corresponding URL fields in `photos`:
     - `thumbnail_url`
     - `processed_url`
     - Keeps `original_url` pointing to the original S3 object.

5. **Metadata Extraction**
   - Reads EXIF and other metadata from the image:
     - `shoot_time` (if present in EXIF).
     - Camera model, orientation, etc. (stored in logs or additional columns if needed).
   - Updates `photos.shoot_time` and any other relevant metadata fields.

6. **Face Detection & Embedding Generation**
   - Sends the image (or a public/temporary S3 URL) to the **DeepFace** microservice.
   - DeepFace returns:
     - Detected face bounding boxes.
     - One or more embeddings per face.
   - For each detected face:
     - Stores embeddings in **Qdrant**:
       - Uses event-specific or global `qdrant_collection`.
       - Receives a `qdrant_point_id` back.
     - Creates a `face_embeddings` record:
       - `photo_id`
       - `face_index` (0-based index)
       - `qdrant_collection`
       - `qdrant_point_id`
       - `embedding_version` (model version)
   - Updates `photos.faces_detected_count` with the number of faces.

7. **Bib Detection (OCR)**
   - Sends the image (or processed region) to the **OCR** service.
   - OCR returns:
     - Candidate bib numbers.
     - Confidence scores for each detection.
   - For each detected bib candidate:
     1. **Find or Create `bibs` Record**
        - Lookup `bibs` by (`event_id`, `bib_number`).
        - If not found, insert a new `bibs` row.
     2. **Create `photo_bibs` Join Rows**
        - Inserts into `photo_bibs`:
          - `photo_id`
          - `bib_id`
          - `source = 'OCR'`
          - `confidence_score`
   - Updates `photos.bibs_detected_count` with the number of bibs linked via OCR.

8. **Database Update & Finalization**
   - If all steps succeed:
     - Sets `photos.processing_status = 'completed'`.
     - Updates `photos.updated_at`.
   - If any non-fatal step fails (e.g., OCR down but DeepFace OK):
     - Optionally:
       - Logs the failure.
       - Still marks `processing_status = 'completed'` but flags partial errors in logs/metrics.
   - If a fatal error occurs (e.g., image unreadable, persistent network failure):
     - Sets `photos.processing_status = 'failed'`.
     - Writes a detailed log entry (potentially into `audit_logs` or structured logging).
   - If using a queue with explicit acknowledgements:
     - **Ack** the message only after successful processing or after deciding to mark as `failed`.
     - Optionally use a **dead-letter queue (DLQ)** for messages that repeatedly fail.

---

## Error Handling, Retries, and Idempotency

- **Retries**
  - Network calls to S3, DeepFace, OCR, and Qdrant use **retry with backoff**.
  - Queue-level retries depend on the queue system:
    - Message visibility timeout / retry count configuration.
    - Dead-letter queues for poison messages.
  - A max retry threshold:
    - Marks `processing_status = 'failed'` to avoid infinite loops.

- **Idempotency**
  - The worker should safely re-process a photo if a message is delivered more than once:
    - Check whether:
      - `thumbnail_url` / `processed_url` are already set.
      - `face_embeddings` already exist for (`photo_id`, `face_index`).
      - `photo_bibs` entries exist for (`photo_id`, `bib_id`, `source = 'OCR'`).
    - Either:
      - Skip already-processed steps, or
      - Replace data in a controlled way (depending on design).

- **Logging & Monitoring**
  - Dedicated logging category for background tasks, e.g.:
    - `RunTag.Background.PhotoProcessor`.
  - Logs include:
    - Photo ID, event ID, photographer ID.
    - External call latencies and statuses (DeepFace, OCR, Qdrant, S3).
    - Error details and retry counts.
    - Queue message metadata (message ID, delivery attempt).
  - Metrics:
    - Number of photos processed per minute.
    - Number of completed vs failed jobs.
    - Average processing time per photo.
    - Queue backlog length and age of oldest message.

---

## Future Extensions

- **Manual Re-Processing**
  - Admin/photographer-triggered reprocess of:
    - Face detection only.
    - Bib detection only.
    - Full pipeline.
  - Can be implemented by publishing a new message to the same queue with a different `reason` / `mode` flag.

- **Versioned Pipelines**
  - Support multiple embedding or OCR model versions:
    - Store `embedding_version` in `face_embeddings`.
    - Potentially store OCR engine/version in `photo_bibs` metadata.

- **Parallelization**
  - Process different steps in separate workers/queues:
    - `ImagePipelineWorker` (validation/resizing/metadata).
    - `FaceWorker` (DeepFace + Qdrant).
    - `BibWorker` (OCR + bib linkage).

---

## Workflow Diagram

```mermaid
flowchart TD

  subgraph Client_and_S3
    A[Photographer Browser] -->|Upload via pre-signed URL| B[S3 Original Image]
    A -->|Notify backend: eventId, photographerId, storage_key| C[API: Register Photo]
  end

  D[(photos table)]
  L[(face_embeddings table)]

  C -->|Create photos row | D
  C -->|Enqueue message| E[[Queue / PhotoProcessing Messages]]

  subgraph BackgroundService[".NET BackgroundService"]
    E --> F[Consume message from queue]
    F -->|Load photo by photoId| D
    F -->|Set processing_status = in_progress| D

    F --> G[Download + Validate Image S3]
    G --> H[Generate Resized Images]
    H -->|Upload thumbnails/processed| B
    H -->|Update thumbnail_url, processed_url| D

    H --> I[Extract EXIF/Metadata]
    I -->|Update shoot_time, metadata| D

    H --> J[Call DeepFace Service]
    J --> K[Store Embeddings in Qdrant]
    K -->|Insert face_embeddings rows| L
    K -->|Update faces_detected_count| D

    H --> M[Call OCR Service]
    M --> N[Find or Create bibs]
    N --> O[Insert photo_bibs rows]
    O -->|Update bibs_detected_count| D

    D --> P{All required steps OK?}
    P -->|Yes| Q[Set processing_status = completed]
    P -->|No after retries| R[Set processing_status = failed]

    Q --> S[Log success & metrics\nAck message]
    R --> T[Log failure & metrics\nAck or dead-letter message]
  end
```
