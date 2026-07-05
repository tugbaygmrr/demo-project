using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using ProductManagementPanel.Models;
using ProductManagementPanel.Resources;
using ProductManagementPanel.Services;
using ProductManagementPanel.ViewModels;

namespace ProductManagementPanel.Controllers;

/// <summary>
/// User &amp; role management. Restricted to administrators — lets an admin
/// assign roles and activate/deactivate accounts, with guards that prevent
/// self-lockout and removing the last administrator.
/// </summary>
[Authorize(Roles = Roles.Admin)]
public class UsersController : Controller
{
    private readonly IUserAdminService _users;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IStringLocalizer<SharedResource> _t;

    public UsersController(
        IUserAdminService users,
        UserManager<ApplicationUser> userManager,
        IStringLocalizer<SharedResource> t)
    {
        _users = users;
        _userManager = userManager;
        _t = t;
    }

    private string CurrentUserId => _userManager.GetUserId(User)!;

    public async Task<IActionResult> Index()
    {
        var model = await _users.GetUsersAsync();
        return View(model);
    }

    public async Task<IActionResult> Edit(string id)
    {
        var model = await _users.GetForEditAsync(id, CurrentUserId);
        if (model is null) return NotFound();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(UserEditViewModel model)
    {
        var (ok, error) = await _users.UpdateAsync(model, CurrentUserId);
        if (!ok)
        {
            TempData["Error"] = _t[error!].Value;
            return RedirectToAction(nameof(Edit), new { id = model.Id });
        }

        TempData["Success"] = _t["Kullanıcı güncellendi."].Value;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id)
    {
        var (ok, error) = await _users.DeleteAsync(id, CurrentUserId);
        TempData[ok ? "Success" : "Error"] = ok ? _t["Kullanıcı silindi."].Value : _t[error!].Value;
        return RedirectToAction(nameof(Index));
    }
}
