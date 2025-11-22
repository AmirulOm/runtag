using System;
using System.Collections.Generic;

namespace Runtag.Data.ViewModels;

public class HomeIndexViewModel
{
    public IEnumerable<EventSummaryDto> RecentEvents { get; set; } = Array.Empty<EventSummaryDto>();
    public IEnumerable<FeatureDto> Features { get; set; } = Array.Empty<FeatureDto>();
    public IEnumerable<TestimonialDto> Testimonials { get; set; } = Array.Empty<TestimonialDto>();
    public IEnumerable<HeroSlideDto> HeroSlides { get; set; } = Array.Empty<HeroSlideDto>();

    public bool IsAuthenticated { get; set; }
    public string? UserRole { get; set; }

    // Hero search section
    public Guid? SelectedEventId { get; set; }
    public string? BibNumber { get; set; }
}

public class EventSummaryDto
{
    public Guid EventId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Location { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? HeroImageUrl { get; set; }
    public string? Slug { get; set; }
}

public class FeatureDto
{
    public string IconCss { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public class TestimonialDto
{
    public string Name { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Quote { get; set; } = string.Empty;
    public string AvatarUrl { get; set; } = string.Empty;
}

public class HeroSlideDto
{
    public string ImageUrl { get; set; } = string.Empty;
    public string AltText { get; set; } = string.Empty;
    public string? AriaLabel { get; set; }
}
