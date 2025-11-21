using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Runtag.Data.Entities.Photos;
using Runtag.Services;

namespace Runtag.Pages.Admin.Photos;

[Authorize(Roles = "Admin")]
public class ViewModel : PageModel
{
	private readonly IEventService _eventService;
	private readonly IPhotoService _photoService;
	private readonly IPhotoStorageService _photoStorageService;

	public ViewModel(
		IEventService eventService,
		IPhotoService photoService,
		IPhotoStorageService photoStorageService)
	{
		_eventService = eventService;
		_photoService = photoService;
		_photoStorageService = photoStorageService;
	}

	[FromQuery]
	public Guid EventId { get; set; }

	public string EventName { get; private set; } = string.Empty;

	public string? EventDescription { get; private set; }

	public List<Photo> Photos { get; private set; } = new();

	public int BatchSize => 100;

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
		EventDescription = ev.Description;

		var photos = await _photoService.GetPhotosForEventsAsync(new[] { eventId });

		Photos = photos
			.Where(p => p.EventId == eventId)
			.OrderByDescending(p => p.CreatedAt)
			.ToList();

		foreach (var photo in Photos)
		{
			var key = string.IsNullOrWhiteSpace(photo.OriginalUrl)
				? photo.StorageKey
				: photo.OriginalUrl;

			if (string.IsNullOrWhiteSpace(key))
			{
				continue;
			}

			var viewUrl = await _photoStorageService.GenerateViewUrlAsync(key);
			photo.OriginalUrl = viewUrl;
		}

		return Page();
	}
}
