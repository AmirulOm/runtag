using System;
using System.Collections.Generic;

namespace Runtag.Data.ViewModels;

public class ParticipantDashboardViewModel
{
    public bool HasUploadedSelfie { get; set; }
    public string? SelfieThumbnailUrl { get; set; }
    public IEnumerable<ParticipantEventSummaryDto> RecentEvents { get; set; } = Array.Empty<ParticipantEventSummaryDto>();
    public IEnumerable<PhotoCardDto> MatchedPhotos { get; set; } = Array.Empty<PhotoCardDto>();
    public IEnumerable<EventFilterOptionDto> EventOptions { get; set; } = Array.Empty<EventFilterOptionDto>();
    public Guid? SelectedEventId { get; set; }
    public string? DisplayName { get; set; }
}

public class ParticipantEventSummaryDto
{
    public Guid EventId { get; set; }
    public string EventName { get; set; } = string.Empty;
    public int MatchedPhotoCount { get; set; }
    public DateTime? LatestPhotoDate { get; set; }
}

public class EventFilterOptionDto
{
    public Guid EventId { get; set; }
    public string EventName { get; set; } = string.Empty;
    public int PhotoCount { get; set; }
    public DateTime? LatestPhotoDate { get; set; }
}

public class PhotoCardDto
{
    public Guid PhotoId { get; set; }
    public Guid EventId { get; set; }
    public string EventName { get; set; } = string.Empty;
    public string? DisplayUrl { get; set; }
    public string? ThumbnailUrl { get; set; }
    public string? FileName { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ShootTime { get; set; }
    public int PriceCents { get; set; }
    public string Currency { get; set; } = "MYR";
    public IReadOnlyCollection<string> BibNumbers { get; set; } = Array.Empty<string>();
    public bool IsInCart { get; set; }
}
