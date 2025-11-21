using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Runtag.Data.Entities;

namespace Runtag.Seeder;

public static class RoleSeeder
{
    /// <summary>
    /// Ensures that all roles defined in <see cref="ApplicationRoles"/> exist in the database.
    /// Call this once at application startup.
    /// </summary>
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("RoleSeeder");

        var roleNames = new[]
        {
            ApplicationRoles.Participant,
            ApplicationRoles.Photographer,
            ApplicationRoles.Admin
        };

        foreach (var roleName in roleNames)
        {
            if (string.IsNullOrWhiteSpace(roleName))
            {
                continue;
            }

            var exists = await roleManager.RoleExistsAsync(roleName);
            if (exists)
            {
                continue;
            }

            var role = new ApplicationRole
            {
                Name = roleName,
                NormalizedName = roleName.ToUpperInvariant()
            };

            var result = await roleManager.CreateAsync(role);
            if (!result.Succeeded)
            {
                var error = string.Join(", ", result.Errors);
                logger.LogError("Failed to create role {RoleName}. Errors: {Errors}", roleName, error);
            }
            else
            {
                logger.LogInformation("Created role {RoleName}.", roleName);
            }
        }
    }
}
