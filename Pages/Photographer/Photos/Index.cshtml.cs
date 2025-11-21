using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Runtag.Data.Entities.Photos;
using Runtag.Services;

namespace Runtag.Pages.Photographer.Photos;

[Authorize(Roles = "Photographer")]
public class IndexModel : PageModel
{
    private readonly IEventService _eventService;
    private readonly IPhotoStorageService _photoStorageService;
    private readonly IPhotoService _photoService;

    public IndexModel(
        IEventService eventService,
        IPhotoStorageService photoStorageService,
        IPhotoService photoService)
    {
        _eventService = eventService;
        _photoStorageService = photoStorageService;
        _photoService = photoService;
    }

    public class UploadInputModel
    {
        public Guid? EventId { get; set; }
        public string? LocalFolderPath { get; set; }
    }

    [BindProperty]
    public UploadInputModel Input { get; set; } = new();

    public List<SelectListItem> EventOptions { get; private set; } = new();

    public class EventPhotoGroup
    {
        public Guid EventId { get; set; }
        public string EventName { get; set; } = string.Empty;
        public List<Photo> Photos { get; set; } = new();
    }

    public List<EventPhotoGroup> EventPhotoGroups { get; private set; } = new();

    /// <summary>
    /// Represents a file that will eventually be uploaded to S3.
    /// For now, this is just a placeholder DTO (we are not reading the local filesystem here).
    /// </summary>
    public class PreparedFileDto
    {
        public string FileName { get; set; } = string.Empty;
        public string? LocalPath { get; set; }
        public string? PresignedUrl { get; set; }
        public string? StorageKey { get; set; }
    }

    public List<PreparedFileDto> PreparedFiles { get; private set; } = new();

    public async Task OnGetAsync()
    {
        await LoadEventsAsync();

        // Load existing photos for the logged-in photographer so we can
        // display them grouped by event in the UI.
        var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
            ?? User.FindFirst("sub")?.Value;

        if (!string.IsNullOrEmpty(userIdClaim) && Guid.TryParse(userIdClaim, out var photographerId))
        {
            var photos = await _photoService.GetPhotosForPhotographerAsync(photographerId);

            EventPhotoGroups = photos
                .GroupBy(p => new { p.EventId, EventName = p.Event.Name })
                .Select(g => new EventPhotoGroup
                {
                    EventId = g.Key.EventId,
                    EventName = g.Key.EventName,
                    Photos = g
                        .OrderByDescending(p => p.CreatedAt)
                        .ToList()
                })
                .Where(g => g.Photos.Any())
                .OrderByDescending(g => g.Photos.Max(p => p.CreatedAt))
                .ToList();

            // For each photo in the grouped result, OriginalUrl currently holds the S3 object key.
            // Replace it with a short-lived pre-signed GET URL for preview thumbnails.
            foreach (var group in EventPhotoGroups)
            {
                foreach (var photo in group.Photos)
                {
                    if (!string.IsNullOrWhiteSpace(photo.OriginalUrl))
                    {
                        var viewUrl = await _photoStorageService.GenerateViewUrlAsync(photo.OriginalUrl);
                        photo.OriginalUrl = viewUrl;
                    }
                }
            }
        }
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await LoadEventsAsync();

        if (!ModelState.IsValid)
        {
            return Page();
        }

        if (Input.EventId is null)
        {
            ModelState.AddModelError("Input.EventId", "Please select an event.");
            return Page();
        }

        if (string.IsNullOrWhiteSpace(Input.LocalFolderPath))
        {
            ModelState.AddModelError("Input.LocalFolderPath", "Please provide a folder path.");
            return Page();
        }

        // NOTE: We are NOT reading the local folder or uploading to S3 here.
        // Instead, this method demonstrates how you will eventually:
        // 1) Use IPhotoStorageService to get pre-signed URLs for each file.
        // 2) Use IPhotoService to persist Photo records after upload.

        // Placeholder sample list of files as if we had enumerated the folder.
        var sampleFiles = new[] { "sample1.jpg", "sample2.jpg", "sample3.jpg" };

        var eventId = Input.EventId.Value;
        var eventEntity = await _eventService.GetByIdAsync(eventId);
        if (eventEntity is null)
        {
            ModelState.AddModelError("Input.EventId", "Selected event could not be found.");
            return Page();
        }

        var userId = Guid.Parse(User.FindFirst("sub")?.Value ?? User.Identity?.Name ?? Guid.Empty.ToString());

        foreach (var file in sampleFiles)
        {
            var (uploadUrl, objectKey) = await _photoStorageService.GenerateUploadUrlAsync(
                eventId,
                eventEntity.Name,
                userId,
                file,
                "image/jpeg");

            PreparedFiles.Add(new PreparedFileDto
            {
                FileName = file,
                LocalPath = System.IO.Path.Combine(Input.LocalFolderPath!, file),
                PresignedUrl = uploadUrl,
                StorageKey = objectKey
            });
        }

        // Example of how you would later call the photo service once uploads succeed:
        // foreach (var prepared in PreparedFiles)
        // {
        //     var originalUrl = $"https://{yourBucket}.s3.amazonaws.com/{prepared.StorageKey}";
        //     await _photoService.CreatePhotoAsync(eventId, userId, prepared.StorageKey!, originalUrl);
        // }

        return Page();
    }

    public class PresignRequest
    {
        public Guid EventId { get; set; }
        public List<PresignFileItem> Files { get; set; } = new();
    }

    public class PresignFileItem
    {
        public string FileName { get; set; } = string.Empty;
        public string RelativePath { get; set; } = string.Empty;
        public string ContentType { get; set; } = "application/octet-stream";
    }

    public class PresignResponse
    {
        public List<PresignedFileInfo> Files { get; set; } = new();
    }

    public class PresignedFileInfo
    {
        public string FileName { get; set; } = string.Empty;
        public string RelativePath { get; set; } = string.Empty;
        public string UploadUrl { get; set; } = string.Empty;
        public string StorageKey { get; set; } = string.Empty;
    }

    public class CompleteUploadRequest
    {
        public Guid EventId { get; set; }
        public List<CompletedFileItem> Files { get; set; } = new();
    }

    public class CompletedFileItem
    {
        public string FileName { get; set; } = string.Empty;
        public string RelativePath { get; set; } = string.Empty;
        public string StorageKey { get; set; } = string.Empty;
    }

    public async Task<IActionResult> OnGetTestAsync()
    {
        Console.WriteLine("Test endpoint hit.");
        return new JsonResult(new { message = "Test endpoint working." });
    }

    // AJAX endpoint: returns pre-signed URLs for a batch of files in a folder.
    public async Task<IActionResult> OnPostPresignAsync([FromBody] PresignRequest request)
    {
        Console.WriteLine($"Presign request received for EventId: {request?.EventId}, Files count: {request?.Files?.Count}");
        if (!User.Identity?.IsAuthenticated ?? true)
        {
            Console.WriteLine("User not authenticated.");
            return new UnauthorizedResult();
        }

        var ev = await _eventService.GetByIdAsync(request.EventId);
        if (ev is null)
        {
            Console.WriteLine("Event not found.");
            return BadRequest("Event not found.");
        }
        Console.WriteLine("Event found.");

        // Get the user ID from the ClaimsPrincipal
        var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value 
            ?? User.FindFirst("sub")?.Value;
        
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            Console.WriteLine("Failed to get valid user ID.");
            return BadRequest("Invalid user id.");
        }


        var response = new PresignResponse();

        foreach (var file in request.Files)
        {
            Console.WriteLine($"Generating presigned URL for file: {file.FileName}, ContentType: {file.ContentType}");
            var (uploadUrl, objectKey) = await _photoStorageService.GenerateUploadUrlAsync(
                request.EventId,
                ev.Name,
                userId,
                file.FileName,
                file.ContentType);

            response.Files.Add(new PresignedFileInfo
            {
                FileName = file.FileName,
                RelativePath = file.RelativePath,
                UploadUrl = uploadUrl,
                StorageKey = objectKey
            });
        }

        return new JsonResult(response);
    }

    // AJAX endpoint: called after successful S3 uploads to create Photo rows in Postgres.
    public async Task<IActionResult> OnPostCompleteAsync([FromBody] CompleteUploadRequest request)
    {
        if (!User.Identity?.IsAuthenticated ?? true)
        {
            return new UnauthorizedResult();
        }

        var ev = await _eventService.GetByIdAsync(request.EventId);
        if (ev is null)
        {
            return BadRequest("Event not found.");
        }

       // Get the user ID from the ClaimsPrincipal
        var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value 
            ?? User.FindFirst("sub")?.Value;
        
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            Console.WriteLine("Failed to get valid user ID.");
            return BadRequest("Invalid user id.");
        }

        var created = new List<Guid>();

        foreach (var file in request.Files)
        {
            if (string.IsNullOrWhiteSpace(file.StorageKey))
            {
                continue;
            }

            // Store the actual S3 object key (path) as the original URL so that
            // we can later generate short-lived pre-signed GET URLs when serving images.
            var originalUrl = file.StorageKey;

            var photo = await _photoService.CreatePhotoAsync(
                request.EventId,
                userId,
                file.StorageKey,
                originalUrl,
                title: file.FileName,
                description: file.RelativePath);

            created.Add(photo.Id);
        }

        return new JsonResult(new { createdCount = created.Count, photoIds = created });
    }

    private async Task LoadEventsAsync()
    {
        var events = await _eventService.GetAllAsync();
        EventOptions = events
            .OrderByDescending(e => e.CreatedAt)
            .Select(e => new SelectListItem
            {
                Value = e.Id.ToString(),
                Text = e.Name
            })
            .ToList();
    }
}
