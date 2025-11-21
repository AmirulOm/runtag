using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Runtag.Data.Entities.Photos;
using Runtag.Services;

namespace Runtag.Pages.Admin.Photos;

[Authorize(Roles = "Admin")]
public class IndexModel : PageModel
{
	private readonly IEventService _eventService;
	private readonly IPhotoService _photoService;
	private readonly IPhotoStorageService _photoStorageService;

	public IndexModel(
		IEventService eventService,
		IPhotoService photoService,
		IPhotoStorageService photoStorageService)
	{
		_eventService = eventService;
		_photoService = photoService;
		_photoStorageService = photoStorageService;
	}

	public List<EventPhotoGroup> EventPhotoGroups { get; private set; } = new();

	public class EventPhotoGroup
	{
		public Guid EventId { get; set; }
		public string EventName { get; set; } = string.Empty;
		public string? EventDescription { get; set; }
		public int TotalPhotos { get; set; }
		public List<PhotoPreview> PreviewPhotos { get; set; } = new();
	}

	public class PhotoPreview
	{
		public string Url { get; set; } = string.Empty;
		public string Label { get; set; } = string.Empty;
	}

	public async Task OnGetAsync()
	{
		var events = await _eventService.GetAllAsync();
		var eventIds = events.Select(e => e.Id).ToList();

		var photos = eventIds.Count > 0
			? await _photoService.GetPhotosForEventsAsync(eventIds)
			: new List<Photo>();

		var photosByEvent = photos
			.GroupBy(p => p.EventId)
			.ToDictionary(g => g.Key, g => g.OrderByDescending(p => p.CreatedAt).ToList());

		var groups = new List<EventPhotoGroup>();

		foreach (var ev in events)
		{
			photosByEvent.TryGetValue(ev.Id, out var eventPhotos);
			eventPhotos ??= new List<Photo>();

			var group = new EventPhotoGroup
			{
				EventId = ev.Id,
				EventName = ev.Name,
				EventDescription = ev.Description,
				TotalPhotos = eventPhotos.Count
			};

			var previewTargets = eventPhotos.Take(4).ToList();
			foreach (var photo in previewTargets)
			{
				var key = string.IsNullOrWhiteSpace(photo.OriginalUrl)
					? photo.StorageKey
					: photo.OriginalUrl;

				if (string.IsNullOrWhiteSpace(key))
				{
					continue;
				}

				var viewUrl = await _photoStorageService.GenerateViewUrlAsync(key);
				group.PreviewPhotos.Add(new PhotoPreview
				{
					Url = viewUrl,
					Label = photo.Title ?? photo.Description ?? photo.StorageKey
				});
			}

			groups.Add(group);
		}

		EventPhotoGroups = groups
			.OrderByDescending(g => g.TotalPhotos)
			.ThenBy(g => g.EventName)
			.ToList();
	}
}
