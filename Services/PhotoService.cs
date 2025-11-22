using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Runtag.Data;
using Runtag.Data.Entities.Photos;

namespace Runtag.Services;

public class PhotoService : IPhotoService
{
    private readonly RuntagDbContext _db;
    private readonly ILogger<PhotoService> _logger;

    public PhotoService(RuntagDbContext db, ILogger<PhotoService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<Photo> CreatePhotoAsync(
        Guid eventId,
        Guid photographerId,
        string storageKey,
        string originalUrl,
        string? title = null,
        string? description = null,
        int priceCents = 0,
        string currency = "MYR")
    {
        if (string.IsNullOrWhiteSpace(storageKey))
        {
            throw new ArgumentException("Storage key is required", nameof(storageKey));
        }

        if (string.IsNullOrWhiteSpace(originalUrl))
        {
            throw new ArgumentException("Original URL is required", nameof(originalUrl));
        }

        var eventExists = await _db.Events.AnyAsync(e => e.Id == eventId && !e.IsDeleted);
        if (!eventExists)
        {
            throw new InvalidOperationException($"Event {eventId} does not exist or is deleted.");
        }

        var userExists = await _db.Users.AnyAsync(u => u.Id == photographerId && !u.IsDeleted);
        if (!userExists)
        {
            throw new InvalidOperationException($"Photographer user {photographerId} does not exist or is deleted.");
        }

        var now = DateTime.UtcNow;

        var photo = new Photo
        {
            Id = Guid.NewGuid(),
            EventId = eventId,
            PhotographerId = photographerId,
            OriginalUrl = originalUrl,
            StorageKey = storageKey,
            Title = title,
            Description = description,
            PriceCents = priceCents,
            Currency = currency,
            VisibilityStatus = "visible",
            ProcessingStatus = "pending",
            FacesDetectedCount = 0,
            BibsDetectedCount = 0,
            ShootTime = null,
            IsDeleted = false,
            CreatedAt = now,
            UpdatedAt = now
        };

        _db.Photos.Add(photo);
        await _db.SaveChangesAsync();

        _logger.LogInformation(
            "Photo created. Id={PhotoId}, EventId={EventId}, PhotographerId={PhotographerId}, StorageKey={StorageKey}",
            photo.Id, photo.EventId, photo.PhotographerId, photo.StorageKey);

        return photo;
    }

    public async Task<List<Photo>> GetPhotosForPhotographerAsync(Guid photographerId, Guid? eventId = null)
    {
        var query = _db.Photos
            .AsNoTracking()
            .Where(p => !p.IsDeleted && p.PhotographerId == photographerId);

        if (eventId.HasValue)
        {
            query = query.Where(p => p.EventId == eventId.Value);
        }

        return await query
            .Include(p => p.Event)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<Photo>> GetPhotosForEventsAsync(IEnumerable<Guid> eventIds)
    {
        var ids = eventIds?
            .Where(id => id != Guid.Empty)
            .Distinct()
            .ToList();

        if (ids is null || ids.Count == 0)
        {
            return new List<Photo>();
        }

        return await _db.Photos
            .AsNoTracking()
            .Where(p => !p.IsDeleted && ids.Contains(p.EventId))
            .Include(p => p.Event)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }

    public async Task<Photo?> GetPhotoForPhotographerAsync(Guid photographerId, Guid photoId)
    {
        if (photographerId == Guid.Empty || photoId == Guid.Empty)
        {
            return null;
        }

        return await _db.Photos
            .AsNoTracking()
            .FirstOrDefaultAsync(p => !p.IsDeleted && p.Id == photoId && p.PhotographerId == photographerId);
    }

    public async Task<List<Photo>> GetPhotosByIdsForPhotographerAsync(Guid photographerId, IEnumerable<Guid> photoIds)
    {
        if (photographerId == Guid.Empty)
        {
            return new List<Photo>();
        }

        var ids = photoIds?
            .Where(id => id != Guid.Empty)
            .Distinct()
            .ToList();

        if (ids is null || ids.Count == 0)
        {
            return new List<Photo>();
        }

        return await _db.Photos
            .AsNoTracking()
            .Where(p => !p.IsDeleted && p.PhotographerId == photographerId && ids.Contains(p.Id))
            .ToListAsync();
    }

    public async Task<int> DeletePhotosAsync(IEnumerable<Guid> photoIds, Guid photographerId)
    {
        if (photographerId == Guid.Empty)
        {
            return 0;
        }

        var ids = photoIds?
            .Where(id => id != Guid.Empty)
            .Distinct()
            .ToList();

        if (ids is null || ids.Count == 0)
        {
            return 0;
        }

        var photos = await _db.Photos
            .Where(p => !p.IsDeleted && p.PhotographerId == photographerId && ids.Contains(p.Id))
            .ToListAsync();

        if (photos.Count == 0)
        {
            return 0;
        }

        var now = DateTime.UtcNow;

        foreach (var photo in photos)
        {
            photo.IsDeleted = true;
            photo.UpdatedAt = now;
        }

        await _db.SaveChangesAsync();

        _logger.LogInformation(
            "Photos deleted. Count={PhotoCount}, PhotographerId={PhotographerId}",
            photos.Count,
            photographerId);

        return photos.Count;
    }
}
