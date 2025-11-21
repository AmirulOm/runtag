using Runtag.Data.Entities.Events;

namespace Runtag.Services;

public interface IEventService
{
    Task<IReadOnlyList<Event>> GetAllAsync();
    Task<Event?> GetByIdAsync(Guid id);
    Task<Event> CreateAsync(string name, string? description, string? location,
        DateOnly? startDate, DateOnly? endDate, string status, string? heroImageUrl);
    Task<Event?> UpdateAsync(Guid id, string name, string? description, string? location,
        DateOnly? startDate, DateOnly? endDate, string status, string? heroImageUrl);
    Task<bool> DeleteAsync(Guid id);
}
