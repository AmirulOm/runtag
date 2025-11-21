using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Runtag.Data.Entities;
using Runtag.Services;

namespace Runtag.Pages.Account;

public class RegisterModel : PageModel
{
    private readonly IAccountService _accountService;

    public RegisterModel(IAccountService accountService)
    {
        _accountService = accountService;
    }

    [BindProperty]
    public RegisterInputModel Input { get; set; } = new();

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        // Public registration is always for participants
        var (succeeded, error) = await _accountService.RegisterAsync(
            Input.UserName,
            Input.Email,
            Input.Password,
            ApplicationRoles.Participant,
            Input.AcceptTerms);

        if (!succeeded)
        {
            ModelState.AddModelError(string.Empty, error ?? "Unable to create account.");
            return Page();
        }

        return RedirectToPage("/Index");
    }
}

public class RegisterInputModel
{
    [Required]
    public string UserName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    [Compare(nameof(Password))]
    public string ConfirmPassword { get; set; } = string.Empty;

    [Required]
    public string Role { get; set; } = ApplicationRoles.Participant; // Public signup is always participant

    [Required]
    [Display(Name = "Accept terms")]
    public bool AcceptTerms { get; set; }
}
