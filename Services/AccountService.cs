using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Runtag.Data;
using Runtag.Data.Entities;

namespace Runtag.Services;

public class AccountService : IAccountService
{
    private readonly RuntagDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly ILogger<AccountService> _logger;

    public AccountService(
        RuntagDbContext db,
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        ILogger<AccountService> logger)
    {
        _db = db;
        _userManager = userManager;
        _signInManager = signInManager;
        _logger = logger;
    }

    public async Task<(bool Succeeded, string? Error)> RegisterAsync(string userName, string email, string password, string role, bool acceptTerms)
    {
        if (!acceptTerms)
        {
            _logger.LogInformation("User {UserName} attempted to register without accepting terms.", userName);
            return (false, "You must accept the terms to create an account.");
        }

        var existing = await _userManager.Users
            .Where(u => u.NormalizedUserName == userName.ToUpper() || u.NormalizedEmail == email.ToUpper())
            .FirstOrDefaultAsync();

        if (existing is not null)
        {
            _logger.LogWarning("Registration failed: duplicate user for username {UserName} or email {Email}.", userName, email);
            return (false, "An account with this email or username already exists.");
        }

        var user = new ApplicationUser
        {
            UserName = userName,
            Email = email,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            IsDeleted = false
        };

        var result = await _userManager.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            var error = result.Errors.FirstOrDefault()?.Description ?? "Failed to create user.";
            _logger.LogError("Registration failed for {UserName}: {Error}", userName, error);
            return (false, error);
        }

        // Assign role using ASP.NET Core Identity roles
        if (!string.IsNullOrWhiteSpace(role))
        {
            var roleResult = await _userManager.AddToRoleAsync(user, role);
            if (!roleResult.Succeeded)
            {
                var error = roleResult.Errors.FirstOrDefault()?.Description ?? "Failed to assign role.";
                _logger.LogError("Failed to assign role {Role} to user {UserName}: {Error}", role, userName, error);
                return (false, error);
            }
        }

        // Optionally sign user in right after registration
        await _signInManager.SignInAsync(user, isPersistent: false);

        _logger.LogInformation("New user registered and signed in. UserId={UserId}, UserName={UserName}", user.Id, user.UserName);

        return (true, null);
    }

    public async Task<(bool Succeeded, string? Error, string? RedirectRole)> LoginAsync(string emailOrUserName, string password, bool rememberMe)
    {
        ApplicationUser? user;
        if (emailOrUserName.Contains('@'))
        {
            user = await _userManager.Users.FirstOrDefaultAsync(u => u.NormalizedEmail == emailOrUserName.ToUpper());
        }
        else
        {
            user = await _userManager.FindByNameAsync(emailOrUserName);
        }

        if (user is null || user.IsDeleted)
        {
            _logger.LogWarning("Login failed for identifier {Identifier}: user not found or deleted.", emailOrUserName);
            return (false, "Invalid login attempt.", null);
        }

        var result = await _signInManager.PasswordSignInAsync(user, password, rememberMe, lockoutOnFailure: false);
        if (!result.Succeeded)
        {
            _logger.LogWarning("Login failed for user {UserId}. Result: {Result}", user.Id, result.ToString());
            return (false, "Invalid login attempt.", null);
        }

        _logger.LogInformation("User logged in successfully. UserId={UserId}, RememberMe={RememberMe}", user.Id, rememberMe);

        // Determine redirect role based on the first role assigned to the user
        var roles = await _userManager.GetRolesAsync(user);
        var primaryRole = roles.FirstOrDefault();

        return (true, null, primaryRole);
    }

    public async Task<(bool Succeeded, string? Error)> SendForgotPasswordAsync(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user is null)
        {
            // Do not reveal that the user does not exist
            _logger.LogInformation("Password reset requested for non-existent email {Email}.", email);
            return (true, null);
        }

        // TODO: generate reset token and send email via your email service.
        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        // For now we just consider the operation successful.
        _logger.LogInformation("Password reset token generated for user {UserId} ({Email}).", user.Id, email);
        _ = token;
        return (true, null);
    }

    public async Task<(bool Succeeded, string? Error, string? TemporaryPassword)> CreatePhotographerAsync(string fullName, string userName, string email)
    {
        // Basic duplicate check (username or email).
        var existing = await _userManager.Users
            .Where(u => u.NormalizedUserName == userName.ToUpper() || u.NormalizedEmail == email.ToUpper())
            .FirstOrDefaultAsync();

        if (existing is not null)
        {
            _logger.LogWarning("CreatePhotographer failed: duplicate user for username {UserName} or email {Email}.", userName, email);
            return (false, "An account with this email or username already exists.", null);
        }

        // For now we use a static temporary password. Later this can be randomized.
        var temporaryPassword = "P@ssw0rd";

        var user = new ApplicationUser
        {
            UserName = userName,
            Email = email,
            FullName = fullName,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            IsDeleted = false
        };

        var result = await _userManager.CreateAsync(user, temporaryPassword);
        if (!result.Succeeded)
        {
            var error = result.Errors.FirstOrDefault()?.Description ?? "Failed to create user.";
            _logger.LogError("CreatePhotographer failed for {UserName}: {Error}", userName, error);
            return (false, error, null);
        }

        // Assign Photographer role.
        var roleResult = await _userManager.AddToRoleAsync(user, ApplicationRoles.Photographer);
        if (!roleResult.Succeeded)
        {
            var error = roleResult.Errors.FirstOrDefault()?.Description ?? "Failed to assign photographer role.";
            _logger.LogError("Failed to assign Photographer role to user {UserName}: {Error}", userName, error);
            return (false, error, null);
        }

        // Do NOT sign the user in – created by admin.

        // TODO: send email to the photographer with the temporary password and instructions to change it.
        _logger.LogInformation("Photographer account created via admin. UserId={UserId}, UserName={UserName}", user.Id, user.UserName);

        return (true, null, temporaryPassword);
    }

    public async Task<(bool Succeeded, string? Error)> UpdateSelfieAsync(Guid userId, string selfieObjectKey)
    {
        if (string.IsNullOrWhiteSpace(selfieObjectKey))
        {
            return (false, "Invalid selfie reference.");
        }

        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user is null || user.IsDeleted)
        {
            _logger.LogWarning("Failed to update selfie for user {UserId}. User not found or deleted.", userId);
            return (false, "User not found.");
        }

        user.SelfieImageUrl = selfieObjectKey;
        user.UpdatedAt = DateTime.UtcNow;

        // TODO: send selfieObjectKey to the image recognition embedding pipeline once available.

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            var error = result.Errors.FirstOrDefault()?.Description ?? "Failed to update selfie.";
            _logger.LogError("Failed to update selfie for user {UserId}: {Error}", userId, error);
            return (false, error);
        }

        _logger.LogInformation("Participant selfie updated successfully. UserId={UserId}", userId);
        return (true, null);
    }
}
