using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Runtag.Services;

namespace Runtag.Pages.Account;

public class ForgotPasswordModel : PageModel
{
    private readonly IAccountService _accountService;

    public ForgotPasswordModel(IAccountService accountService)
    {
        _accountService = accountService;
    }

    [BindProperty]
    public ForgotPasswordInputModel Input { get; set; } = new();

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var (succeeded, error) = await _accountService.SendForgotPasswordAsync(Input.Email);
        if (!succeeded)
        {
            ModelState.AddModelError(string.Empty, error ?? "Unable to process request.");
            return Page();
        }

        // In a real app, you might redirect to a confirmation page
        return RedirectToPage("/Index");
    }
}

public class ForgotPasswordInputModel
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
}
