using Microsoft.AspNetCore.Identity;

namespace ProductManagementPanel.Models;

/// <summary>
/// Extends the default IdentityUser so we can store domain-specific
/// profile data (full name, last login) alongside the Identity columns.
/// Keeping this small avoids bloating the auth tables.
/// </summary>
public class ApplicationUser : IdentityUser
{
    public string? FullName { get; set; }

    public DateTime? LastLoginAt { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
