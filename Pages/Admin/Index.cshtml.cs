using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Runtag.Pages.Admin;

[Authorize(Roles = "Admin")]
public class IndexModel : PageModel
{
    public int TotalActiveUsers { get; set; }
    public int TotalPurchases { get; set; }
    public int TotalEvents { get; set; }
    public int TotalPhotos { get; set; }

    public List<EventImageCountDto>? EventImageCounts { get; set; }
    public List<QueueMetricDto>? QueueMetrics { get; set; }

    public void OnGet()
    {
        // TODO: Replace with real data queries from DbContext
        TotalActiveUsers = 0;
        TotalPurchases = 0;
        TotalEvents = 0;
        TotalPhotos = 0;

        EventImageCounts = new List<EventImageCountDto>();
        QueueMetrics = new List<QueueMetricDto>();
    }
}

public class EventImageCountDto
{
    public Guid EventId { get; set; }
    public string EventName { get; set; } = string.Empty;
    public int PhotoCount { get; set; }
}

public class QueueMetricDto
{
    public string QueueName { get; set; } = string.Empty;
    public int PendingJobs { get; set; }
    public int FailedJobs { get; set; }
}
