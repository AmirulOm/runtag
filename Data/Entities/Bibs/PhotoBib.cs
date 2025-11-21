using Runtag.Data.Entities.Photos;

namespace Runtag.Data.Entities.Bibs;

public class PhotoBib
{
    public Guid Id { get; set; }
    public Guid PhotoId { get; set; }
    public Guid BibId { get; set; }
    public string Source { get; set; } = default!; // OCR / Manual
    public decimal? ConfidenceScore { get; set; }
    public DateTime CreatedAt { get; set; }

    public Photo Photo { get; set; } = default!;
    public Bib Bib { get; set; } = default!;
}
