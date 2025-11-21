using System.Security.Claims;
using System.Threading.Tasks;

namespace Runtag.Services;

public interface IAccountService
{
    Task<(bool Succeeded, string? Error)> RegisterAsync(string userName, string email, string password, string role, bool acceptTerms);

    Task<(bool Succeeded, string? Error, string? RedirectRole)> LoginAsync(string emailOrUserName, string password, bool rememberMe);

    Task<(bool Succeeded, string? Error)> SendForgotPasswordAsync(string email);

    /// <summary>
    /// Creates a photographer account on behalf of an admin, with a temporary password and no automatic sign-in.
    /// </summary>
    /// <param name="fullName">Full name to store in <see cref="ApplicationUser.FullName"/>.</param>
    /// <param name="userName">Username for login.</param>
    /// <param name="email">User email.</param>
    /// <returns>Tuple indicating success, error message if any, and the generated temporary password.</returns>
    Task<(bool Succeeded, string? Error, string? TemporaryPassword)> CreatePhotographerAsync(string fullName, string userName, string email);
}
