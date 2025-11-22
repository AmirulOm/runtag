using System;
using System.IO;
using System.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Runtag.Data;
using Runtag.Data.Entities;
using Runtag.Data.ViewModels;
using Runtag.Services;

namespace Runtag.Pages.Participant;

[Authorize(Roles = "Participant")]
public class IndexModel : PageModel
{
    private readonly RuntagDbContext _dbContext;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IPhotoStorageService _photoStorageService;

    public IndexModel(
        RuntagDbContext dbContext,
        UserManager<ApplicationUser> userManager,
        IPhotoStorageService photoStorageService)
    {
        _dbContext = dbContext;
        _userManager = userManager;
        _photoStorageService = photoStorageService;
    }

    [BindProperty(SupportsGet = true)]
    public Guid? EventId { get; set; }

    public ParticipantDashboardViewModel ViewModel { get; private set; } = new();

    public async Task<IActionResult> OnGetAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return Challenge();
        }

        var selfiePreviewUrl = await ResolvePhotoUrlAsync(user.SelfieImageUrl);

        var photos = await _dbContext.Photos
            .AsNoTracking()
            .Include(p => p.Event)
            .Include(p => p.PhotoBibs).ThenInclude(pb => pb.Bib)
            .Where(p => !p.IsDeleted)
            .OrderByDescending(p => p.ShootTime ?? p.CreatedAt)
            .ToListAsync();

        var matchedPhotos = new List<PhotoCardDto>(photos.Count);
        foreach (var photo in photos)
        {
            var displayUrl = await ResolvePhotoUrlAsync(photo.ThumbnailUrl);
            if (string.IsNullOrWhiteSpace(displayUrl))
            {
                displayUrl = await ResolvePhotoUrlAsync(photo.ProcessedUrl);
            }

            if (string.IsNullOrWhiteSpace(displayUrl))
            {
                displayUrl = await ResolvePhotoUrlAsync(photo.OriginalUrl);
            }

            matchedPhotos.Add(new PhotoCardDto
            {
                PhotoId = photo.Id,
                EventId = photo.EventId,
                EventName = photo.Event?.Name ?? "Untitled Event",
                DisplayUrl = displayUrl,
                ThumbnailUrl = displayUrl,
                FileName = ExtractFileName(photo.StorageKey, displayUrl ?? photo.OriginalUrl ?? photo.ThumbnailUrl),
                CreatedAt = photo.CreatedAt,
                ShootTime = photo.ShootTime,
                PriceCents = photo.PriceCents,
                Currency = photo.Currency,
                BibNumbers = photo.PhotoBibs
                    .Where(pb => pb.Bib != null && !string.IsNullOrWhiteSpace(pb.Bib.BibNumber))
                    .Select(pb => pb.Bib!.BibNumber)
                    .Distinct()
                    .ToArray(),
                IsInCart = false
            });
        }

        var eventOptions = matchedPhotos
            .GroupBy(p => new { p.EventId, p.EventName })
            .Select(group => new EventFilterOptionDto
            {
                EventId = group.Key.EventId,
                EventName = group.Key.EventName,
                PhotoCount = group.Count(),
                LatestPhotoDate = group.Max(p => p.ShootTime ?? p.CreatedAt)
            })
            .OrderByDescending(e => e.LatestPhotoDate ?? DateTime.MinValue)
            .ToList();

        var selectedEventId = EventId;
        if (!selectedEventId.HasValue && eventOptions.Any())
        {
            selectedEventId = eventOptions.First().EventId;
            EventId = selectedEventId;
        }

        var filteredPhotos = selectedEventId.HasValue
            ? matchedPhotos.Where(p => p.EventId == selectedEventId.Value).ToList()
            : matchedPhotos;

        ViewModel = new ParticipantDashboardViewModel
        {
            HasUploadedSelfie = !string.IsNullOrWhiteSpace(user.SelfieImageUrl),
            SelfieThumbnailUrl = selfiePreviewUrl ?? user.SelfieImageUrl,
            EventOptions = eventOptions,
            SelectedEventId = selectedEventId,
            MatchedPhotos = filteredPhotos,
            RecentEvents = eventOptions.Select(o => new ParticipantEventSummaryDto
            {
                EventId = o.EventId,
                EventName = o.EventName,
                MatchedPhotoCount = o.PhotoCount,
                LatestPhotoDate = o.LatestPhotoDate
            }).ToList(),
            DisplayName = user.FullName ?? user.UserName ?? user.Email
        };

        ViewData["Title"] = "Your race photos";
        ViewData["ParticipantUserName"] = ViewModel.DisplayName ?? "Runner";

        return Page();
    }

    private async Task<string?> ResolvePhotoUrlAsync(string? storedValue)
    {
        if (string.IsNullOrWhiteSpace(storedValue))
        {
            return null;
        }

        if (Uri.TryCreate(storedValue, UriKind.Absolute, out var uri) &&
            (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp))
        {
            return storedValue;
        }

        return await _photoStorageService.GenerateViewUrlAsync(storedValue);
    }

    private static string? ExtractFileName(string? storageKey, string? source)
    {
        if (!string.IsNullOrWhiteSpace(storageKey))
        {
            var candidate = Path.GetFileName(storageKey);
            if (!string.IsNullOrWhiteSpace(candidate))
            {
                return candidate;
            }
        }

        if (!string.IsNullOrWhiteSpace(source) && Uri.TryCreate(source, UriKind.Absolute, out var uri))
        {
            var candidate = Path.GetFileName(uri.AbsolutePath);
            if (!string.IsNullOrWhiteSpace(candidate))
            {
                return candidate;
            }
        }

        if (!string.IsNullOrWhiteSpace(source))
        {
            return Path.GetFileName(source);
        }

        return null;
    }
}
