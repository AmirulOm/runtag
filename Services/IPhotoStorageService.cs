using Runtag.Data.Entities.Photos;

namespace Runtag.Services;

public interface IPhotoStorageService
{
    /// <summary>
    /// Generate a pre-signed URL for uploading a photo to S3 for a specific event and photographer.
    /// The object key structure is: <event_name+event_id>/<photographer_user_id>/<fileName>
    /// </summary>
    /// <param name="eventId">The event id.</param>
    /// <param name="eventName">The event name (used in the folder prefix; will be slugified).</param>
    /// <param name="photographerUserId">The photographer's user id.</param>
    /// <param name="fileName">The file name to upload (e.g. original filename or generated id).</param>
    /// <param name="contentType">The MIME type of the file (e.g. image/jpeg).</param>
    /// <param name="expiresIn">How long the pre-signed URL is valid for.</param>
    /// <returns>The pre-signed URL and the S3 object key.</returns>
    Task<(string UploadUrl, string ObjectKey)> GenerateUploadUrlAsync(
        Guid eventId,
        string eventName,
        Guid photographerUserId,
        string fileName,
        string contentType,
        TimeSpan? expiresIn = null);

    /// <summary>
    /// Generate a pre-signed URL for viewing (GET) an existing photo object in S3.
    /// The object key should be the exact S3 key that was previously returned by
    /// <see cref="GenerateUploadUrlAsync"/> and stored on the <see cref="Photo"/> entity.
    /// </summary>
    /// <param name="objectKey">The S3 object key of the photo.</param>
    /// <param name="expiresIn">How long the pre-signed URL is valid for.</param>
    /// <returns>A pre-signed GET URL for the object.</returns>
    Task<string> GenerateViewUrlAsync(string objectKey, TimeSpan? expiresIn = null);
}
