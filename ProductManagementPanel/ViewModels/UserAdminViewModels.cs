using System.ComponentModel.DataAnnotations;

namespace ProductManagementPanel.ViewModels;

/// <summary>Row model for the admin user list.</summary>
public class UserListItem
{
    public string Id { get; set; } = string.Empty;
    public string? FullName { get; set; }
    public string Email { get; set; } = string.Empty;
    public IList<string> Roles { get; set; } = new List<string>();
    public bool IsActive { get; set; }
    public DateTime? LastLoginAt { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>Edit form: assign roles and toggle the account's active state.</summary>
public class UserEditViewModel
{
    public string Id { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;
    public string? FullName { get; set; }

    /// <summary>All role names available to assign.</summary>
    public List<string> AllRoles { get; set; } = new();

    /// <summary>Roles selected via checkboxes (bound on POST).</summary>
    public List<string> SelectedRoles { get; set; } = new();

    [Display(Name = "Aktif hesap")]
    public bool IsActive { get; set; }

    /// <summary>True when the row is the currently signed-in admin (limits self-editing).</summary>
    public bool IsSelf { get; set; }
}
