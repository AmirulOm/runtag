using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Runtag.Pages.Participant.BibSearch;

public class IndexModel : PageModel
{
	[BindProperty(SupportsGet = true)]
	public string? BibNumber { get; set; }

	[BindProperty(SupportsGet = true)]
	public string? EventId { get; set; }

	public IReadOnlyList<SelectListItem> EventOptions { get; private set; } = Array.Empty<SelectListItem>();

	public IReadOnlyList<MockPhotoResult> SearchResults { get; private set; } = Array.Empty<MockPhotoResult>();

	public void OnGet()
	{
		EventOptions = BuildEventOptions();
		SearchResults = BuildMockResults();
		ViewData["Title"] = "Find photos by bib";
	}

	private IReadOnlyList<SelectListItem> BuildEventOptions()
	{
		var marathonId = Guid.Parse("9C18370E-30CA-4A25-AF15-4D1EC65ABC51").ToString();
		var nightRunId = Guid.Parse("2E3036BC-7BB9-45BB-9B57-8FB5C2F9C9A3").ToString();
		var funRunId = Guid.Parse("FC638252-2D3D-47DD-9CAC-6C7F5E0AE7BA").ToString();

		return new List<SelectListItem>
		{
			new("All events", string.Empty) { Selected = string.IsNullOrWhiteSpace(EventId) },
			new("KL Marathon 2025", marathonId) { Selected = EventId == marathonId },
			new("Putrajaya Night Run", nightRunId) { Selected = EventId == nightRunId },
			new("Community Fun Run", funRunId) { Selected = EventId == funRunId }
		};
	}

	private static IReadOnlyList<MockPhotoResult> BuildMockResults()
	{
		return new List<MockPhotoResult>
		{
			new(
				"Finish line burst",
				"KL Marathon 2025",
				"42 KM",
				DateTime.UtcNow.AddHours(-2),
				"https://images.unsplash.com/photo-1452626038306-9aae5e071dd3?auto=format&fit=crop&w=640&q=80"),
			new(
				"Mid-race focus",
				"Putrajaya Night Run",
				"21 KM",
				DateTime.UtcNow.AddHours(-5),
				"https://images.unsplash.com/photo-1508609349937-5ec4ae374ebf?auto=format&fit=crop&w=640&q=80"),
			new(
				"Team selfie at start",
				"Community Fun Run",
				"5 KM",
				DateTime.UtcNow.AddHours(-12),
				"https://images.unsplash.com/photo-1461896836934-ffe607ba8211?auto=format&fit=crop&w=640&q=80")
		};
	}

	public record MockPhotoResult(
		string Title,
		string EventName,
		string DistanceLabel,
		DateTime UploadedAt,
		string? ThumbnailUrl)
	{
		public string UploadedAgo => UploadedAt.ToLocalTime().ToString("MMM d, h:mm tt");
	}
}
