using Runtag.Data.Entities.Photos;

namespace Runtag.Data.Entities.Faces;

public class ParticipantFace
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid? ReferencePhotoId { get; set; }
    public Guid FaceEmbeddingId { get; set; }
    public string? Label { get; set; }
    public DateTime CreatedAt { get; set; }

    public ApplicationUser User { get; set; } = default!;
    public Photo? ReferencePhoto { get; set; }
    public FaceEmbedding FaceEmbedding { get; set; } = default!;
}
