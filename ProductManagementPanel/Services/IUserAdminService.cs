using ProductManagementPanel.ViewModels;

namespace ProductManagementPanel.Services;

public interface IUserAdminService
{
    Task<List<UserListItem>> GetUsersAsync();
    Task<UserEditViewModel?> GetForEditAsync(string id, string currentUserId);

    /// <summary>Applies role + active-state changes. Returns a Turkish error key on failure.</summary>
    Task<(bool Ok, string? Error)> UpdateAsync(UserEditViewModel model, string currentUserId);

    Task<(bool Ok, string? Error)> DeleteAsync(string id, string currentUserId);
}
