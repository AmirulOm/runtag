namespace Runtag.Data.Entities.Events;

public class EventPage
{
    public Guid Id { get; set; }
    public Guid EventId { get; set; }
    public string Slug { get; set; } = default!;
    public string Title { get; set; } = default!;
    public string? Subtitle { get; set; }
    public string? HeroImageUrl { get; set; }
    public string? ContentHtml { get; set; }
    public string? SeoMetaTitle { get; set; }
    public string? SeoMetaDescription { get; set; }
    public bool IsPublished { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public Event Event { get; set; } = default!;
}
