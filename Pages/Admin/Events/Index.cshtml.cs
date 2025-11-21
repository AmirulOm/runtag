using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Runtag.Data.Entities.Events;
using Runtag.Services;

namespace Runtag.Pages.Admin.Events;

[Authorize(Roles = "Admin")]
public class IndexModel : PageModel
{
    private readonly IEventService _eventService;

    public IndexModel(IEventService eventService)
    {
        _eventService = eventService;
    }

    public IList<EventListItemViewModel> Events { get; set; } = new List<EventListItemViewModel>();

    [BindProperty]
    public CreateEventInputModel CreateInput { get; set; } = new();

    public async Task OnGetAsync()
    {
        var events = await _eventService.GetAllAsync();
        Events = events.Select(e => new EventListItemViewModel
        {
            Id = e.Id,
            Name = e.Name,
            Description = e.Description,
            Location = e.Location,
            StartDate = e.StartDate,
            EndDate = e.EndDate,
            Status = e.Status,
            HeroImageUrl = e.EventPages.FirstOrDefault()?.HeroImageUrl
        }).ToList();
    }

    public async Task<IActionResult> OnPostCreateAsync()
    {
        if (!ModelState.IsValid)
        {
            await OnGetAsync();
            return Page();
        }

        await _eventService.CreateAsync(CreateInput.Name, CreateInput.Description, CreateInput.Location,
            CreateInput.StartDate, CreateInput.EndDate, CreateInput.Status, CreateInput.HeroImageUrl);

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostEditAsync(Guid id, string name, string? description, string? location,
        DateOnly? startDate, DateOnly? endDate, string status, string? heroImageUrl)
    {
        await _eventService.UpdateAsync(id, name, description, location, startDate, endDate, status, heroImageUrl);
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(Guid id)
    {
        await _eventService.DeleteAsync(id);
        return RedirectToPage();
    }
}

public class CreateEventInputModel
{
    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    [StringLength(255)]
    public string? Location { get; set; }

    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }

    [Required]
    [RegularExpression("^(upcoming|active|archived|cancelled)$")]
    public string Status { get; set; } = "upcoming";

    [Url]
    public string? HeroImageUrl { get; set; }
}

public class EventListItemViewModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Location { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? HeroImageUrl { get; set; }
}
