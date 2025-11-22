using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Runtag.Data;
using Runtag.Data.Entities;
using Runtag.Data.ViewModels;

namespace Runtag.Pages;

public class IndexModel : PageModel
{
    private readonly ILogger<IndexModel> _logger;
    private readonly RuntagDbContext _db;

    public IndexModel(ILogger<IndexModel> logger, RuntagDbContext db)
    {
        _logger = logger;
        _db = db;
    }

    public HomeIndexViewModel ViewModel { get; private set; } = new();

    public IActionResult OnGet()
    {
        // If user is authenticated, redirect to their respective dashboard
        if (User?.Identity?.IsAuthenticated == true)
        {
            if (User.IsInRole(ApplicationRoles.Admin))
            {
                return RedirectToPage("/Admin/Index");
            }

            if (User.IsInRole(ApplicationRoles.Photographer))
            {
                return RedirectToPage("/Photographer/Index");
            }

            if (User.IsInRole(ApplicationRoles.Participant))
            {
                return RedirectToPage("/Participant/Index");
            }
        }

        var recentEvents = _db.Events
            .OrderByDescending(e => e.StartDate)
            .Take(5)
            .Select(e => new EventSummaryDto
            {
                EventId = e.Id,
                Name = e.Name,
                Location = e.Location,
                StartDate = e.StartDate.HasValue ? e.StartDate.Value.ToDateTime(TimeOnly.MinValue) : null,
                EndDate = e.EndDate.HasValue ? e.EndDate.Value.ToDateTime(TimeOnly.MinValue) : null,
            })
            .ToList();

        ViewModel = new HomeIndexViewModel
        {
            IsAuthenticated = User?.Identity?.IsAuthenticated ?? false,
            UserRole = User?.Claims.FirstOrDefault(c => c.Type == "role")?.Value,
            RecentEvents = recentEvents,
            Features = GetDefaultFeatures(),
            Testimonials = GetDefaultTestimonials(),
            HeroSlides = GetDefaultHeroSlides()
        };

        return Page();
    }

    private static IEnumerable<FeatureDto> GetDefaultFeatures() => new[]
    {
        new FeatureDto
        {
            IconCss = "bi bi-search",
            Title = "Find your race photos fast",
            Description = "Search by selfie or bib number and discover your best race moments in seconds."
        },
        new FeatureDto
        {
            IconCss = "bi bi-camera",
            Title = "Photographer-friendly uploads",
            Description = "Bulk upload, automatic face & bib detection, and simple pricing tools."
        },
        new FeatureDto
        {
            IconCss = "bi bi-credit-card",
            Title = "Secure payments",
            Description = "BillPlz-powered checkout with instant access to purchased high-res images."
        }
    };

    private static IEnumerable<TestimonialDto> GetDefaultTestimonials() => new[]
    {
        new TestimonialDto
        {
            Name = "Aina, Marathon Runner",
            Role = ApplicationRoles.Participant,
            Quote = "I found all my race photos in minutes just by uploading one selfie.",
            AvatarUrl = "https://s3-runtag-dev.s3.ap-southeast-1.amazonaws.com/public/aina.png"
        },
        new TestimonialDto
        {
            Name = "Hafiz, Event Photographer",
            Role = ApplicationRoles.Photographer,
            Quote = "Uploading thousands of photos and getting paid has never been this smooth.",
            AvatarUrl = "https://s3-runtag-dev.s3.ap-southeast-1.amazonaws.com/public/Hafiz.png"
        }
    };

    private static IEnumerable<HeroSlideDto> GetDefaultHeroSlides() => new[]
    {
        new HeroSlideDto
        {
            ImageUrl = "https://s3-runtag-dev.s3.ap-southeast-1.amazonaws.com/public/P01.jpg",
           
        },
        new HeroSlideDto
        {
            ImageUrl = "https://s3-runtag-dev.s3.ap-southeast-1.amazonaws.com/public/07183889.jpg",
      
        },
        new HeroSlideDto
        {
            ImageUrl = "https://s3-runtag-dev.s3.ap-southeast-1.amazonaws.com/public/07182569.jpg",
        },
        new HeroSlideDto
        {
            ImageUrl = "https://s3-runtag-dev.s3.ap-southeast-1.amazonaws.com/public/07183322.jpg",
        }

    };
}
