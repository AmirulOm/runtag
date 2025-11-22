using Runtag.Data.Entities.Photos;

namespace Runtag.Services;

public interface IPhotoService
{
    /// <summary>
    /// Creates a new Photo row representing an uploaded original image.
    /// </summary>
    /// <param name="eventId">The associated event id.</param>
    /// <param name="photographerId">The uploading photographer user id.</param>
    /// <param name="storageKey">The S3 object key.</param>
    /// <param name="originalUrl">The S3 public or CDN URL to the original image.</param>
    /// <param name="title">Optional title for the photo.</param>
    /// <param name="description">Optional description.</param>
    /// <param name="priceCents">Initial price in cents (defaults to 0).</param>
    /// <param name="currency">Currency code, defaults to MYR.</param>
    /// <returns>The created Photo entity.</returns>
    Task<Photo> CreatePhotoAsync(
        Guid eventId,
        Guid photographerId,
        string storageKey,
        string originalUrl,
        string? title = null,
        string? description = null,
        int priceCents = 0,
        string currency = "MYR");

    /// <summary>
    /// Returns photos for a photographer, optionally filtered to a single event.
    /// </summary>
    /// <param name="photographerId">The photographer user id.</param>
    /// <param name="eventId">Optional event id filter.</param>
    Task<List<Photo>> GetPhotosForPhotographerAsync(Guid photographerId, Guid? eventId = null);

    /// <summary>
    /// Returns photos for a set of events. Used by admin dashboards.
    /// </summary>
    /// <param name="eventIds">Ids of events to include.</param>
    Task<List<Photo>> GetPhotosForEventsAsync(IEnumerable<Guid> eventIds);

    /// <summary>
    /// Returns a single photo owned by a photographer.
    /// </summary>
    /// <param name="photographerId">The photographer user id.</param>
    /// <param name="photoId">Photo id.</param>
    Task<Photo?> GetPhotoForPhotographerAsync(Guid photographerId, Guid photoId);

    /// <summary>
    /// Returns specific photos owned by a photographer filtered by ids.
    /// </summary>
    /// <param name="photographerId">The photographer user id.</param>
    /// <param name="photoIds">Photo ids to retrieve.</param>
    Task<List<Photo>> GetPhotosByIdsForPhotographerAsync(Guid photographerId, IEnumerable<Guid> photoIds);

    /// <summary>
    /// Soft deletes photos owned by a photographer.
    /// </summary>
    /// <param name="photoIds">Photo ids to delete.</param>
    /// <param name="photographerId">Photographer owner id.</param>
    /// <returns>Number of rows updated.</returns>
    Task<int> DeletePhotosAsync(IEnumerable<Guid> photoIds, Guid photographerId);
}
