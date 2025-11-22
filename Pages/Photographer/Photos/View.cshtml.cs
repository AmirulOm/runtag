using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using Runtag.Data.Entities.Photos;
using Runtag.Services;
using System.Linq;
using System.Security.Claims;

namespace Runtag.Pages.Photographer.Photos;

[Authorize(Roles = "Photographer")]
public class ViewModel : PageModel
{
    private readonly IEventService _eventService;
    private readonly IPhotoService _photoService;
    private readonly IPhotoStorageService _photoStorageService;
    private readonly ILogger<ViewModel> _logger;

    public ViewModel(
        IEventService eventService,
        IPhotoService photoService,
        IPhotoStorageService photoStorageService,
        ILogger<ViewModel> logger)
    {
        _eventService = eventService;
        _photoService = photoService;
        _photoStorageService = photoStorageService;
        _logger = logger;
    }

    [BindProperty(SupportsGet = true)]
    public Guid EventId { get; set; }

    public string EventName { get; private set; } = string.Empty;

    public List<Photo> Photos { get; private set; } = new();

    [BindProperty]
    public List<Guid> SelectedPhotoIds { get; set; } = new();

    [TempData]
    public string? StatusMessage { get; set; }

    [TempData]
    public string? ErrorMessage { get; set; }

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

        if (!TryGetPhotographerId(out var photographerId))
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

    public async Task<IActionResult> OnPostDeleteAsync(Guid photoId)
    {
        if (!TryGetPhotographerId(out var photographerId))
        {
            return RedirectToPage("/Account/Login");
        }

        if (photoId == Guid.Empty)
        {
            ErrorMessage = "Invalid photo selection.";
            return RedirectToPage(new { eventId = EventId });
        }

        var photo = await _photoService.GetPhotoForPhotographerAsync(photographerId, photoId);
        if (photo is null || photo.EventId != EventId)
        {
            ErrorMessage = "Photo could not be found.";
            return RedirectToPage(new { eventId = EventId });
        }

        try
        {
            await _photoStorageService.DeleteAsync(photo.StorageKey);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete photo {PhotoId} from storage", photo.Id);
            ErrorMessage = "Unable to delete the photo from storage. Please try again.";
            return RedirectToPage(new { eventId = EventId });
        }

        var removed = await _photoService.DeletePhotosAsync(new[] { photo.Id }, photographerId);
        if (removed == 0)
        {
            ErrorMessage = "Photo was already deleted.";
        }
        else
        {
            StatusMessage = "Photo deleted.";
        }

        return RedirectToPage(new { eventId = EventId });
    }

    public async Task<IActionResult> OnPostBulkDeleteAsync()
    {
        if (!TryGetPhotographerId(out var photographerId))
        {
            return RedirectToPage("/Account/Login");
        }

        SelectedPhotoIds = SelectedPhotoIds
            ?.Where(id => id != Guid.Empty)
            .Distinct()
            .ToList()
            ?? new List<Guid>();

        if (SelectedPhotoIds.Count == 0)
        {
            ErrorMessage = "Select at least one photo to delete.";
            return RedirectToPage(new { eventId = EventId });
        }

        var photos = await _photoService.GetPhotosByIdsForPhotographerAsync(photographerId, SelectedPhotoIds);
        photos = photos.Where(p => p.EventId == EventId).ToList();

        if (photos.Count == 0)
        {
            ErrorMessage = "No matching photos were found.";
            return RedirectToPage(new { eventId = EventId });
        }

        var deletablePhotoIds = new List<Guid>();

        foreach (var photo in photos)
        {
            try
            {
                await _photoStorageService.DeleteAsync(photo.StorageKey);
                deletablePhotoIds.Add(photo.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete photo {PhotoId} from storage", photo.Id);
            }
        }

        if (deletablePhotoIds.Count == 0)
        {
            ErrorMessage = "Unable to delete the selected photos.";
            return RedirectToPage(new { eventId = EventId });
        }

        var removed = await _photoService.DeletePhotosAsync(deletablePhotoIds, photographerId);

        if (removed == 0)
        {
            ErrorMessage = "The selected photos were already deleted.";
        }
        else if (removed < SelectedPhotoIds.Count)
        {
            StatusMessage = $"{removed} photo(s) deleted. Some photos could not be removed.";
        }
        else
        {
            StatusMessage = $"{removed} photo(s) deleted.";
        }

        return RedirectToPage(new { eventId = EventId });
    }

    private bool TryGetPhotographerId(out Guid photographerId)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? User.FindFirst("sub")?.Value;

        return Guid.TryParse(userIdClaim, out photographerId);
    }
}
