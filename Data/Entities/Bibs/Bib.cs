using Runtag.Data.Entities.Events;
using Runtag.Data.Entities.Photos;

namespace Runtag.Data.Entities.Bibs;

public class Bib
{
    public Guid Id { get; set; }
    public Guid EventId { get; set; }
    public string BibNumber { get; set; } = default!;
    public string? ParticipantName { get; set; }
    public string? ParticipantEmail { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public Event Event { get; set; } = default!;
    public ICollection<PhotoBib> PhotoBibs { get; set; } = new List<PhotoBib>();
}
