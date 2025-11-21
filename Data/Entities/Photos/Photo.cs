using Runtag.Data.Entities.Bibs;
using Runtag.Data.Entities.Events;
using Runtag.Data.Entities.Faces;

namespace Runtag.Data.Entities.Photos;

public class Photo
{
    public Guid Id { get; set; }
    public Guid EventId { get; set; }
    public Guid PhotographerId { get; set; }
    public string OriginalUrl { get; set; } = default!;
    public string? ThumbnailUrl { get; set; }
    public string? ProcessedUrl { get; set; }
    public string StorageKey { get; set; } = default!;
    public string? Title { get; set; }
    public string? Description { get; set; }
    public int PriceCents { get; set; }
    public string Currency { get; set; } = "MYR";
    public string VisibilityStatus { get; set; } = "visible";
    public string ProcessingStatus { get; set; } = "pending";
    public int FacesDetectedCount { get; set; }
    public int BibsDetectedCount { get; set; }
    public DateTime? ShootTime { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public Event Event { get; set; } = default!;
    public ApplicationUser Photographer { get; set; } = default!;
    public ICollection<PhotoBib> PhotoBibs { get; set; } = new List<PhotoBib>();
    public ICollection<FaceEmbedding> FaceEmbeddings { get; set; } = new List<FaceEmbedding>();
}
