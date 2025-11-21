using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Runtag.Pages.Photographer;

[Authorize(Roles = "Photographer")]
public class IndexModel : PageModel
{
    public PhotographerDashboardViewModel ViewModel { get; private set; } = new();

    public void OnGet()
    {
        // TODO: Replace with real data from DbContext
        ViewModel = new PhotographerDashboardViewModel
        {
            ActiveEvents = new List<PhotographerEventSummaryDto>(),
            PhotoStats = new PhotoStatsSummaryDto(),
            Sales = new SalesSummaryDto { Currency = "MYR" },
            RecentOrders = new List<RecentOrderSummaryDto>()
        };
    }
}

public class PhotographerDashboardViewModel
{
    public IEnumerable<PhotographerEventSummaryDto> ActiveEvents { get; set; } = new List<PhotographerEventSummaryDto>();
    public PhotoStatsSummaryDto PhotoStats { get; set; } = new();
    public SalesSummaryDto Sales { get; set; } = new();
    public IEnumerable<RecentOrderSummaryDto> RecentOrders { get; set; } = new List<RecentOrderSummaryDto>();
}

public class PhotographerEventSummaryDto
{
    public Guid EventId { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime? Date { get; set; }
    public int PhotoCount { get; set; }
    public int PendingProcessingCount { get; set; }
}

public class PhotoStatsSummaryDto
{
    public int TotalPhotos { get; set; }
    public int ProcessedPhotos { get; set; }
    public int FailedPhotos { get; set; }
}

public class SalesSummaryDto
{
    public int TotalRevenueCents { get; set; }
    public int PendingPayoutCents { get; set; }
    public int TotalOrders { get; set; }
    public string Currency { get; set; } = "MYR";
}

public class RecentOrderSummaryDto
{
    public Guid OrderId { get; set; }
    public DateTime CreatedAt { get; set; }
    public int PhotographerShareCents { get; set; }
    public string Currency { get; set; } = "MYR";
}
