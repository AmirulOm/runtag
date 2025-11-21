using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Runtag.Services;

namespace Runtag.Pages.Account;

public class LoginModel : PageModel
{
    private readonly IAccountService _accountService;

    public LoginModel(IAccountService accountService)
    {
        _accountService = accountService;
    }

    [BindProperty]
    public LoginInputModel Input { get; set; } = new();

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var (succeeded, error, role) = await _accountService.LoginAsync(Input.EmailOrUserName, Input.Password, Input.RememberMe);
        if (!succeeded)
        {
            ModelState.AddModelError(string.Empty, error ?? "Invalid login attempt.");
            return Page();
        }

        if (string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase))
        {
            return RedirectToPage("/Admin/Index");
        }

        if (string.Equals(role, "Photographer", StringComparison.OrdinalIgnoreCase))
        {
            return RedirectToPage("/Photographer/Index");
        }

        if (string.Equals(role, "Runner", StringComparison.OrdinalIgnoreCase))
        {
            return RedirectToPage("/Participant/Index");
        }

        return RedirectToPage("/Index");
    }
}

public class LoginInputModel
{
    [Required]
    public string EmailOrUserName { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    public bool RememberMe { get; set; }
}
