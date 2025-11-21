# Database Schema

This document outlines the database schema for the RunTag.ai application.  
It is intended to be implemented using .NET 9, Entity Framework Core, and PostgreSQL.

The schema is aligned with the conceptual models and flows described in `runtag.md`.

---

## Conventions

- **Primary keys**
  - Prefer `UUID` (`uuid` in PostgreSQL) for primary keys.
  - Named as `Id` in EF entities; in the database, table-level PK column is `id`.
- **Timestamps**
  - `created_at` and `updated_at` are `timestamp with time zone` (a.k.a. `timestamptz`).
  - `created_at` default: `now()`.
  - `updated_at` managed by application or triggers.
- **Soft delete**
  - Use `is_deleted boolean default false` where applicable (e.g., Users, Photos, Events).
- **Audit**
  - Optionally use `created_by`, `updated_by` (`uuid` → `users.id`) where needed.
- **Naming**
  - Tables: `snake_case`, pluralized (e.g., `users`, `events`).
  - Foreign keys: `[entity]_id` (e.g., `user_id`, `event_id`).
- **Identity Framework**
  - ASP.NET Core Identity is used with **custom table names without the `AspNet` prefix**:
    - `users`, `roles`, `user_roles`, `user_claims`, `role_claims`, `user_logins`, `user_tokens`.

---

## Users & Identity

RunTag.ai uses ASP.NET Core Identity with customized table names.

### Users

Represents any user in the system: runners, photographers, admins.

- **Table:** `users` (Identity user table)

**Columns**

- `id` (uuid, PK, default `gen_random_uuid()`)
- `user_name` (varchar(256), unique, not null)
- `normalized_user_name` (varchar(256), unique, not null)
- `email` (varchar(256), not null)
- `normalized_email` (varchar(256), not null)
- `email_confirmed` (boolean, not null, default false)
- `password_hash` (varchar(255), null)
- `security_stamp` (varchar(100), null)
- `concurrency_stamp` (varchar(100), null)
- `phone_number` (varchar(30), null)
- `phone_number_confirmed` (boolean, not null, default false)
- `two_factor_enabled` (boolean, not null, default false)
- `lockout_end` (timestamptz, null)
- `lockout_enabled` (boolean, not null, default true)
- `access_failed_count` (int, not null, default 0)

**Domain-specific profile fields (extensions)**

- `full_name` (varchar(150), null)
- `role` (varchar(20), not null) – enum-like: `Runner`, `Photographer`, `Admin`
- `profile_image_url` (varchar(500), null) – profile/avatar image
- `address` (text, null) – free-form postal address
- `selfie_image_url` (varchar(500), null) – dedicated selfie image used for verification/embeddings
- `is_deleted` (boolean, not null, default false)
- `created_at` (timestamptz, not null, default now())
- `updated_at` (timestamptz, not null, default now())

**Indexes & Constraints**

- Unique index on `normalized_user_name` (where `is_deleted = false` if using partial index).
- Index or unique index on `normalized_email`.
- Optional CHECK constraint for role:
  - `role in ('Runner','Photographer','Admin')`.

---

### Roles

Based on ASP.NET Core Identity roles, with custom table names.

- **Table:** `roles`

**Columns**

- `id` (uuid, PK, default `gen_random_uuid()`)
- `name` (varchar(256), unique, not null)
- `normalized_name` (varchar(256), unique, not null)
- `concurrency_stamp` (varchar(100), null)

---

### UserRoles

Join table linking users and roles (Identity).

- **Table:** `user_roles`

**Columns**

- `user_id` (uuid, FK → `users.id`, not null)
- `role_id` (uuid, FK → `roles.id`, not null)

**Constraints**

- PK: (`user_id`, `role_id`)

---

### UserClaims

- **Table:** `user_claims`

**Columns**

- `id` (int, PK, identity)
- `user_id` (uuid, FK → `users.id`, not null)
- `claim_type` (text, null)
- `claim_value` (text, null)

---

### RoleClaims

- **Table:** `role_claims`

**Columns**

- `id` (int, PK, identity)
- `role_id` (uuid, FK → `roles.id`, not null)
- `claim_type` (text, null)
- `claim_value` (text, null)

---

### UserLogins

- **Table:** `user_logins`

**Columns**

- `login_provider` (varchar(128), not null)
- `provider_key` (varchar(128), not null)
- `provider_display_name` (varchar(256), null)
- `user_id` (uuid, FK → `users.id`, not null)

**Constraints**

- PK: (`login_provider`, `provider_key`)

---

### UserTokens

- **Table:** `user_tokens`

**Columns**

- `user_id` (uuid, FK → `users.id`, not null)
- `login_provider` (varchar(128), not null)
- `name` (varchar(128), not null)
- `value` (text, null)

**Constraints**

- PK: (`user_id`, `login_provider`, `name`)

---

## Events & Photos

### Events

Represents a marathon/race event.

- **Table:** `events`

**Columns**

- `id` (uuid, PK, default `gen_random_uuid()`)
- `name` (varchar(200), not null)
- `description` (text, null)
- `location` (varchar(255), null)
- `start_date` (date, null)
- `end_date` (date, null)
- `status` (varchar(20), not null, default 'upcoming')  
  - CHECK: `status in ('upcoming','active','archived','cancelled')`
- `organizer_user_id` (uuid, null, FK → `users.id`)
- `is_deleted` (boolean, not null, default false)
- `created_at` (timestamptz, not null, default now())
- `updated_at` (timestamptz, not null, default now())

**Indexes**

- Index on `status`.
- Index on `start_date`, `end_date`.
- Index on `organizer_user_id`.

---

### EventPages

Stores event landing page details/content for newly created events.

- **Table:** `event_pages`

**Columns**

- `id` (uuid, PK, default `gen_random_uuid()`)
- `event_id` (uuid, not null, FK → `events.id`)
- `slug` (varchar(200), not null) – URL-friendly identifier, e.g. `kl-marathon-2025`
- `title` (varchar(255), not null)
- `subtitle` (varchar(255), null)
- `hero_image_url` (varchar(500), null)
- `content_html` (text, null) – rich description/FAQ, etc.
- `seo_meta_title` (varchar(255), null)
- `seo_meta_description` (varchar(500), null)
- `is_published` (boolean, not null, default false)
- `created_at` (timestamptz, not null, default now())
- `updated_at` (timestamptz, not null, default now())

**Constraints & Indexes**

- Unique constraint on (`event_id`).
- Unique constraint on (`slug`).
- Index on `is_published`.

---

### Photos

Metadata describing uploaded images.

- **Table:** `photos`

**Columns**

- `id` (uuid, PK, default `gen_random_uuid()`)
- `event_id` (uuid, not null, FK → `events.id`)
- `photographer_id` (uuid, not null, FK → `users.id`)
- `original_url` (varchar(500), not null) – S3 URL or key
- `thumbnail_url` (varchar(500), null)
- `processed_url` (varchar(500), null) – e.g., face-cropped/optimized
- `storage_key` (varchar(500), not null) – raw S3 object key
- `title` (varchar(200), null)
- `description` (text, null)
- `price_cents` (int, not null, default 0) – price in smallest currency unit
- `currency` (char(3), not null, default 'MYR')
- `visibility_status` (varchar(20), not null, default 'visible')  
  - CHECK: `visibility_status in ('visible','hidden')`
- `processing_status` (varchar(20), not null, default 'pending')  
  - CHECK: `processing_status in ('pending','in_progress','completed','failed')`
- `faces_detected_count` (int, not null, default 0)
- `bibs_detected_count` (int, not null, default 0)
- `shoot_time` (timestamptz, null) – EXIF / provided
- `is_deleted` (boolean, not null, default false)
- `created_at` (timestamptz, not null, default now())
- `updated_at` (timestamptz, not null, default now())

**Indexes**

- Index on (`event_id`, `processing_status`).
- Index on (`photographer_id`, `created_at`).
- Index on `visibility_status`.

---

## Bibs & PhotoBibs

### Bibs

Represents a logical bib number under a specific event.  
May optionally be pre-populated by event organizers with participant info.

- **Table:** `bibs`

**Columns**

- `id` (uuid, PK, default `gen_random_uuid()`)
- `event_id` (uuid, not null, FK → `events.id`)
- `bib_number` (varchar(50), not null)
- `participant_name` (varchar(200), null) – optional name associated with bib
- `participant_email` (varchar(255), null) – optional email associated with bib
- `created_at` (timestamptz, not null, default now())
- `updated_at` (timestamptz, not null, default now())

**Constraints & Indexes**

- Unique constraint on (`event_id`, `bib_number`).
- Index on `bib_number` for fast search within an event.
- Optional index on `participant_email`.

---

### PhotoBibs

Join table linking photos and bibs with OCR/manual context.

- **Table:** `photo_bibs`

**Columns**

- `id` (uuid, PK, default `gen_random_uuid()`)
- `photo_id` (uuid, not null, FK → `photos.id`)
- `bib_id` (uuid, not null, FK → `bibs.id`)
- `source` (varchar(20), not null)  
  - CHECK: `source in ('OCR','Manual')`
- `confidence_score` (numeric(5,2), null) – e.g., 0–100
- `created_at` (timestamptz, not null, default now())

**Constraints & Indexes**

- Unique constraint on (`photo_id`, `bib_id`, `source`) to avoid duplicates.
- Index on (`bib_id`, `photo_id`).

---

## Face Embeddings & Participant Faces

### FaceEmbeddings

Reference between photos and Qdrant (or similar) vector entries.

- **Table:** `face_embeddings`

**Columns**

- `id` (uuid, PK, default `gen_random_uuid()`)
- `photo_id` (uuid, not null, FK → `photos.id`)
- `face_index` (int, not null, default 0) – if multiple faces per photo
- `qdrant_collection` (varchar(100), not null)
- `qdrant_point_id` (varchar(100), not null) – ID used in Qdrant
- `embedding_version` (varchar(50), null) – to handle model versioning
- `created_at` (timestamptz, not null, default now())

**Constraints & Indexes**

- Unique constraint on (`photo_id`, `face_index`).
- Index on (`qdrant_collection`, `qdrant_point_id`).

---

### ParticipantFaces

Links users (participants) to face embeddings for personalized search.

- **Table:** `participant_faces`

**Columns**

- `id` (uuid, PK, default `gen_random_uuid()`)
- `user_id` (uuid, not null, FK → `users.id`)
- `reference_photo_id` (uuid, null, FK → `photos.id`) – if stored in system
- `face_embedding_id` (uuid, not null, FK → `face_embeddings.id`)
- `label` (varchar(100), null) – optional descriptor
- `created_at` (timestamptz, not null, default now())

**Indexes**

- Index on `user_id`.
- Index on `face_embedding_id`.

---

## Orders, Order Items, and Payments

### Orders

Represents a purchase transaction created by a runner/participant.

- **Table:** `orders`

**Columns**

- `id` (uuid, PK, default `gen_random_uuid()`)
- `user_id` (uuid, not null, FK → `users.id`) – buyer
- `status` (varchar(20), not null, default 'pending')  
  - CHECK: `status in ('pending','paid','failed','refunded','cancelled')`
- `total_amount_cents` (int, not null, default 0)
- `currency` (char(3), not null, default 'MYR')
- `payment_id` (uuid, null, FK → `payments.id`) – convenience reference
- `created_at` (timestamptz, not null, default now())
- `paid_at` (timestamptz, null)
- `updated_at` (timestamptz, not null, default now())

**Indexes**

- Index on (`user_id`, `created_at`).
- Index on `status`.

---

### OrderItems

Links orders to purchased photos (or products).

- **Table:** `order_items`

**Columns**

- `id` (uuid, PK, default `gen_random_uuid()`)
- `order_id` (uuid, not null, FK → `orders.id`)
- `photo_id` (uuid, not null, FK → `photos.id`)
- `price_cents` (int, not null) – price at time of purchase
- `currency` (char(3), not null, default 'MYR')
- `license_type` (varchar(50), not null, default 'personal')  
  - e.g., `personal`, `commercial`, `web_only`, etc.
- `resolution_type` (varchar(50), not null, default 'original')  
  - e.g., `thumbnail`, `medium`, `high`, `original`
- `quantity` (int, not null, default 1)

**Constraints & Indexes**

- Index on `order_id`.
- Unique constraint on (`order_id`, `photo_id`, `license_type`, `resolution_type`) if you want to prevent duplicates.

---

### Payments

Stores BillPlz (or other gateway) transaction records.

- **Table:** `payments`

**Columns**

- `id` (uuid, PK, default `gen_random_uuid()`)
- `order_id` (uuid, not null, FK → `orders.id`)
- `external_payment_id` (varchar(100), not null) – BillPlz payment ID
- `provider` (varchar(50), not null, default 'BillPlz')
- `amount_cents` (int, not null)
- `currency` (char(3), not null, default 'MYR')
- `status` (varchar(20), not null)  
  - CHECK: `status in ('pending','paid','failed','refunded')`
- `gateway_response` (jsonb, null) – raw/normalized response for auditing
- `paid_at` (timestamptz, null)
- `created_at` (timestamptz, not null, default now())
- `updated_at` (timestamptz, not null, default now())

**Constraints & Indexes**

- Unique index on `external_payment_id`.
- Index on (`order_id`, `status`).

---

## Withdrawals & Earnings

### Withdrawals

Withdrawal requests from photographers.

- **Table:** `withdrawals`

**Columns**

- `id` (uuid, PK, default `gen_random_uuid()`)
- `user_id` (uuid, not null, FK → `users.id`) – photographer
- `amount_cents` (int, not null)
- `currency` (char(3), not null, default 'MYR')
- `status` (varchar(20), not null, default 'requested')  
  - CHECK: `status in ('requested','approved','paid','rejected')`
- `method` (varchar(50), null) – e.g., `bank_transfer`, `ewallet`
- `payout_reference` (varchar(100), null) – external payout ID
- `requested_at` (timestamptz, not null, default now())
- `processed_at` (timestamptz, null)
- `notes` (text, null)

**Indexes**

- Index on (`user_id`, `status`).
- Index on `requested_at`.

---

### PhotographerEarnings (Optional)

If you want to explicitly track earnings per order/item:

- **Table:** `photographer_earnings` (optional)

**Columns**

- `id` (uuid, PK, default `gen_random_uuid()`)
- `order_item_id` (uuid, not null, FK → `order_items.id`)
- `photographer_id` (uuid, not null, FK → `users.id`)
- `amount_cents` (int, not null)
- `currency` (char(3), not null, default 'MYR')
- `created_at` (timestamptz, not null, default now())
- `withdrawal_id` (uuid, null, FK → `withdrawals.id`) – if already withdrawn

**Indexes**

- Index on `photographer_id`.
- Index on `withdrawal_id`.

---

## Misc / Supporting Tables

### Audit Logs (Optional)

Generic table for auditing important actions.

- **Table:** `audit_logs`

**Columns**

- `id` (uuid, PK, default `gen_random_uuid()`)
- `user_id` (uuid, null, FK → `users.id`)
- `action` (varchar(100), not null)
- `entity_type` (varchar(100), null)
- `entity_id` (uuid, null)
- `details` (jsonb, null)
- `created_at` (timestamptz, not null, default now())

---

## Relationships Summary

- `users` 1–many `photos` (via `photographer_id`)
- `users` 1–many `orders` (buyer via `user_id`)
- `users` 1–many `withdrawals`
- `events` 1–1 `event_pages`
- `events` 1–many `photos`
- `events` 1–many `bibs`
- `bibs` optionally carry `participant_name` / `participant_email`
- `photos` many–many `bibs` via `photo_bibs`
- `photos` 1–many `face_embeddings`
- `face_embeddings` 1–many `participant_faces`
- `orders` 1–many `order_items`
- `orders` 1–many `payments`
- `payments` optionally 1–1 back to `orders` (via `orders.payment_id`)

This schema should be directly translatable to EF Core entity classes, Identity configuration (custom table names), and migrations.