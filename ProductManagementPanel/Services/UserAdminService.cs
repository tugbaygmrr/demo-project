using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProductManagementPanel.Models;
using ProductManagementPanel.ViewModels;

namespace ProductManagementPanel.Services;

/// <summary>
/// Admin-facing user management: list users, assign/remove roles and
/// activate/deactivate accounts. Deactivation uses Identity's lockout
/// (LockoutEnd in the far future) so a passive user cannot sign in.
/// Guards prevent an admin from locking themselves out or removing the
/// last remaining administrator.
/// </summary>
public class UserAdminService : IUserAdminService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IAuditService _audit;

    public UserAdminService(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IAuditService audit)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _audit = audit;
    }

    private static bool IsActive(ApplicationUser u) =>
        !u.LockoutEnd.HasValue || u.LockoutEnd.Value <= DateTimeOffset.UtcNow;

    public async Task<List<UserListItem>> GetUsersAsync()
    {
        var users = await _userManager.Users.OrderBy(u => u.Email).ToListAsync();
        var list = new List<UserListItem>();
        foreach (var u in users)
        {
            list.Add(new UserListItem
            {
                Id = u.Id,
                FullName = u.FullName,
                Email = u.Email ?? "",
                Roles = await _userManager.GetRolesAsync(u),
                IsActive = IsActive(u),
                LastLoginAt = u.LastLoginAt,
                CreatedAt = u.CreatedAt
            });
        }
        return list;
    }

    public async Task<UserEditViewModel?> GetForEditAsync(string id, string currentUserId)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user is null) return null;

        return new UserEditViewModel
        {
            Id = user.Id,
            Email = user.Email ?? "",
            FullName = user.FullName,
            AllRoles = await _roleManager.Roles.Select(r => r.Name!).ToListAsync(),
            SelectedRoles = (await _userManager.GetRolesAsync(user)).ToList(),
            IsActive = IsActive(user),
            IsSelf = user.Id == currentUserId
        };
    }

    public async Task<(bool Ok, string? Error)> UpdateAsync(UserEditViewModel model, string currentUserId)
    {
        var user = await _userManager.FindByIdAsync(model.Id);
        if (user is null) return (false, "Kullanıcı bulunamadı.");

        var currentRoles = await _userManager.GetRolesAsync(user);
        var selected = model.SelectedRoles ?? new List<string>();
        var isSelf = user.Id == currentUserId;
        var removingAdmin = currentRoles.Contains(Roles.Admin) && !selected.Contains(Roles.Admin);

        // --- Safety guards ---
        if (isSelf && removingAdmin)
            return (false, "Kendi yönetici rolünüzü kaldıramazsınız.");

        if (isSelf && !model.IsActive)
            return (false, "Kendi hesabınızı pasifleştiremezsiniz.");

        if (removingAdmin)
        {
            var adminCount = (await _userManager.GetUsersInRoleAsync(Roles.Admin)).Count;
            if (adminCount <= 1)
                return (false, "Sistemde en az bir yönetici kalmalıdır.");
        }

        // --- Apply role changes ---
        var toAdd = selected.Except(currentRoles).Where(r => Roles.All.Contains(r)).ToList();
        var toRemove = currentRoles.Except(selected).ToList();
        if (toAdd.Count > 0) await _userManager.AddToRolesAsync(user, toAdd);
        if (toRemove.Count > 0) await _userManager.RemoveFromRolesAsync(user, toRemove);

        // --- Apply active/passive state ---
        if (model.IsActive)
        {
            await _userManager.SetLockoutEndDateAsync(user, null);
        }
        else
        {
            await _userManager.SetLockoutEnabledAsync(user, true);
            await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);
        }

        await _audit.LogAsync(AuditActions.UserUpdated, "User", user.Id,
            $"{user.Email}: roller [{string.Join(", ", selected)}], durum {(model.IsActive ? "Aktif" : "Pasif")}.");

        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> DeleteAsync(string id, string currentUserId)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user is null) return (false, "Kullanıcı bulunamadı.");

        if (user.Id == currentUserId)
            return (false, "Kendi hesabınızı silemezsiniz.");

        if (await _userManager.IsInRoleAsync(user, Roles.Admin))
        {
            var adminCount = (await _userManager.GetUsersInRoleAsync(Roles.Admin)).Count;
            if (adminCount <= 1)
                return (false, "Sistemde en az bir yönetici kalmalıdır.");
        }

        var email = user.Email;
        var result = await _userManager.DeleteAsync(user);
        if (!result.Succeeded)
            return (false, "Kullanıcı silinemedi.");

        await _audit.LogAsync(AuditActions.UserDeleted, "User", id, $"{email} silindi.");
        return (true, null);
    }
}
