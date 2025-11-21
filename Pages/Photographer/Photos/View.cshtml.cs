using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Runtag.Data.Entities.Photos;
using Runtag.Services;

namespace Runtag.Pages.Photographer.Photos;

[Authorize(Roles = "Photographer")]
public class ViewModel : PageModel
{
    private readonly IEventService _eventService;
    private readonly IPhotoService _photoService;
    private readonly IPhotoStorageService _photoStorageService;

    public ViewModel(IEventService eventService, IPhotoService photoService, IPhotoStorageService photoStorageService)
    {
        _eventService = eventService;
        _photoService = photoService;
        _photoStorageService = photoStorageService;
    }

    [FromQuery]
    public Guid EventId { get; set; }

    public string EventName { get; private set; } = string.Empty;

    public List<Photo> Photos { get; private set; } = new();

    public async Task<IActionResult> OnGetAsync(Guid eventId)
    {
        if (eventId == Guid.Empty)
        {
            return RedirectToPage("./Index");
        }

        EventId = eventId;

        var ev = await _eventService.GetByIdAsync(eventId);
        if (ev is null)
        {
            return RedirectToPage("./Index");
        }

        EventName = ev.Name;

        var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
            ?? User.FindFirst("sub")?.Value;

        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var photographerId))
        {
            return RedirectToPage("/Account/Login");
        }

        Photos = await _photoService.GetPhotosForPhotographerAsync(photographerId, eventId);

        // For each photo, OriginalUrl currently holds the S3 object key.
        // Replace it with a short-lived pre-signed GET URL so the client can view the image.
        foreach (var photo in Photos)
        {
            if (!string.IsNullOrWhiteSpace(photo.OriginalUrl))
            {
                // Use OriginalUrl as the stored S3 key.
                var viewUrl = await _photoStorageService.GenerateViewUrlAsync(photo.OriginalUrl);
                photo.OriginalUrl = viewUrl;
            }
        }

        return Page();
    }
}
