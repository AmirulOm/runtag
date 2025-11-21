using Runtag.Data.Entities.Bibs;
using Runtag.Data.Entities.Photos;

namespace Runtag.Data.Entities.Events;

public class Event
{
    public Guid Id { get; set; }
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public string? Location { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public string Status { get; set; } = "upcoming";
    public Guid? OrganizerUserId { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public ApplicationUser? OrganizerUser { get; set; }
    public ICollection<EventPage> EventPages { get; set; } = new List<EventPage>();
    public ICollection<Photo> Photos { get; set; } = new List<Photo>();
    public ICollection<Bib> Bibs { get; set; } = new List<Bib>();
}
