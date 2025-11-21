using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Runtag.Data.Entities;
using Runtag.Services;

namespace Runtag.Pages.Admin.Users;

[Authorize(Roles = ApplicationRoles.Admin)]
public class IndexModel : PageModel
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IAccountService _accountService;

    public IndexModel(UserManager<ApplicationUser> userManager, IAccountService accountService)
    {
        _userManager = userManager;
        _accountService = accountService;
    }

    public IList<PhotographerRow> Photographers { get; set; } = new List<PhotographerRow>();

    [BindProperty]
    public CreatePhotographerInput CreateInput { get; set; } = new();

    [TempData]
    public string? StatusMessage { get; set; }

    public class PhotographerRow
    {
        public Guid UserId { get; set; }
        public string? FullName { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string? Email { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreatePhotographerInput
    {
        public string FullName { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }

    public async Task OnGetAsync()
    {
        await LoadPhotographersAsync();
    }

    public async Task<IActionResult> OnPostCreateAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadPhotographersAsync();
            return Page();
        }

        var (succeeded, error, _) = await _accountService.CreatePhotographerAsync(
            CreateInput.FullName,
            CreateInput.UserName,
            CreateInput.Email);

        if (!succeeded)
        {
            ModelState.AddModelError(string.Empty, error ?? "Failed to create photographer.");
            await LoadPhotographersAsync();
            return Page();
        }

        StatusMessage = "Photographer account created.";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(Guid id)
    {
        var user = await _userManager.Users.FirstOrDefaultAsync(u => u.Id == id);
        if (user is null)
        {
            StatusMessage = "User not found.";
            return RedirectToPage();
        }

        user.IsDeleted = true;
        user.UpdatedAt = DateTime.UtcNow;
        await _userManager.UpdateAsync(user);

        StatusMessage = "Photographer account removed.";
        return RedirectToPage();
    }

    private async Task LoadPhotographersAsync()
    {
        var allPhotographers = await _userManager.Users
            .Where(u => !u.IsDeleted)
            .ToListAsync();

        var list = new List<PhotographerRow>();

        foreach (var u in allPhotographers)
        {
            var roles = await _userManager.GetRolesAsync(u);
            if (!roles.Contains(ApplicationRoles.Photographer))
            {
                continue;
            }

            list.Add(new PhotographerRow
            {
                UserId = u.Id,
                FullName = u.FullName,
                UserName = u.UserName ?? string.Empty,
                Email = u.Email,
                IsActive = !u.IsDeleted,
                CreatedAt = u.CreatedAt
            });
        }

        Photographers = list
            .OrderByDescending(p => p.CreatedAt)
            .ToList();
    }
}
