using Microsoft.AspNetCore.Identity;

namespace Runtag.Data.Entities;

public class ApplicationUser : IdentityUser<Guid>
{
    public string? FullName { get; set; }

    public string? ProfileImageUrl { get; set; }

    public string? Address { get; set; }

    public string? SelfieImageUrl { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}
