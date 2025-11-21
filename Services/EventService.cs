using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Runtag.Data;
using Runtag.Data.Entities.Events;

namespace Runtag.Services;

public class EventService : IEventService
{
    private readonly RuntagDbContext _db;
    private readonly ILogger<EventService> _logger;

    public EventService(RuntagDbContext db, ILogger<EventService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<IReadOnlyList<Event>> GetAllAsync()
    {
        return await _db.Events
            .Include(e => e.EventPages)
            .Where(e => !e.IsDeleted)
            .OrderByDescending(e => e.CreatedAt)
            .ToListAsync();
    }

    public async Task<Event?> GetByIdAsync(Guid id)
    {
        return await _db.Events
            .Include(e => e.EventPages)
            .FirstOrDefaultAsync(e => e.Id == id && !e.IsDeleted);
    }

    public async Task<Event> CreateAsync(string name, string? description, string? location,
        DateOnly? startDate, DateOnly? endDate, string status, string? heroImageUrl)
    {
        var now = DateTime.UtcNow;

        var entity = new Event
        {
            Id = Guid.NewGuid(),
            Name = name,
            Description = description,
            Location = location,
            StartDate = startDate,
            EndDate = endDate,
            Status = status,
            IsDeleted = false,
            CreatedAt = now,
            UpdatedAt = now
        };

        // Optionally create a basic EventPage with hero image only for now.
        if (!string.IsNullOrWhiteSpace(heroImageUrl))
        {
            entity.EventPages.Add(new EventPage
            {
                Id = Guid.NewGuid(),
                EventId = entity.Id,
                Title = name,
                Slug = GenerateSlug(name),
                HeroImageUrl = heroImageUrl,
                IsPublished = false,
                CreatedAt = now,
                UpdatedAt = now
            });
        }

        _db.Events.Add(entity);
        await _db.SaveChangesAsync();

        _logger.LogInformation("Event created. Id={EventId}, Name={Name}", entity.Id, entity.Name);

        return entity;
    }

    public async Task<Event?> UpdateAsync(Guid id, string name, string? description, string? location,
        DateOnly? startDate, DateOnly? endDate, string status, string? heroImageUrl)
    {
        var entity = await _db.Events
            .Include(e => e.EventPages)
            .FirstOrDefaultAsync(e => e.Id == id && !e.IsDeleted);

        if (entity is null)
        {
            _logger.LogWarning("Attempt to update non-existent event {EventId}", id);
            return null;
        }

        entity.Name = name;
        entity.Description = description;
        entity.Location = location;
        entity.StartDate = startDate;
        entity.EndDate = endDate;
        entity.Status = status;
        entity.UpdatedAt = DateTime.UtcNow;

        var page = entity.EventPages.FirstOrDefault();
        if (!string.IsNullOrWhiteSpace(heroImageUrl))
        {
            if (page is null)
            {
                var now = DateTime.UtcNow;
                page = new EventPage
                {
                    Id = Guid.NewGuid(),
                    EventId = entity.Id,
                    Title = name,
                    Slug = GenerateSlug(name),
                    HeroImageUrl = heroImageUrl,
                    IsPublished = false,
                    CreatedAt = now,
                    UpdatedAt = now
                };
                entity.EventPages.Add(page);
            }
            else
            {
                page.Title = name;
                page.HeroImageUrl = heroImageUrl;
                page.UpdatedAt = DateTime.UtcNow;
            }
        }

        await _db.SaveChangesAsync();

        _logger.LogInformation("Event updated. Id={EventId}, Name={Name}", entity.Id, entity.Name);

        return entity;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var entity = await _db.Events.FirstOrDefaultAsync(e => e.Id == id && !e.IsDeleted);
        if (entity is null)
        {
            _logger.LogWarning("Attempt to delete non-existent event {EventId}", id);
            return false;
        }

        entity.IsDeleted = true;
        entity.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        _logger.LogInformation("Event soft-deleted. Id={EventId}", entity.Id);
        return true;
    }

    private static string GenerateSlug(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) return Guid.NewGuid().ToString("n");

        var slug = new string(name
            .ToLowerInvariant()
            .Where(c => char.IsLetterOrDigit(c) || char.IsWhiteSpace(c) || c == '-')
            .ToArray());

        slug = string.Join('-', slug.Split(' ', StringSplitOptions.RemoveEmptyEntries));

        return slug.Length > 200 ? slug[..200] : slug;
    }
}
