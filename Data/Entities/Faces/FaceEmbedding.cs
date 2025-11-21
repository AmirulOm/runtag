using Runtag.Data.Entities.Photos;

namespace Runtag.Data.Entities.Faces;

public class FaceEmbedding
{
    public Guid Id { get; set; }
    public Guid PhotoId { get; set; }
    public int FaceIndex { get; set; }
    public string QdrantCollection { get; set; } = default!;
    public string QdrantPointId { get; set; } = default!;
    public string? EmbeddingVersion { get; set; }
    public DateTime CreatedAt { get; set; }

    public Photo Photo { get; set; } = default!;
    public ICollection<ParticipantFace> ParticipantFaces { get; set; } = new List<ParticipantFace>();
}
