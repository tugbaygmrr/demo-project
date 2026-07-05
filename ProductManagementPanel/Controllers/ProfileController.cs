using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using ProductManagementPanel.Models;
using ProductManagementPanel.Resources;
using ProductManagementPanel.ViewModels;

namespace ProductManagementPanel.Controllers;

/// <summary>
/// Lets any signed-in user manage their own profile: update their display
/// name and change their password (requires the current password).
/// </summary>
[Authorize]
public class ProfileController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IStringLocalizer<SharedResource> _t;

    public ProfileController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IStringLocalizer<SharedResource> t)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _t = t;
    }

    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null) return NotFound();
        return View(BuildPage(user));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateProfile(ProfileViewModel model)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null) return NotFound();

        if (!ModelState.IsValid)
            return View(nameof(Index), new ProfilePageViewModel { Profile = model });

        user.FullName = model.FullName.Trim();
        await _userManager.UpdateAsync(user);

        TempData["Success"] = _t["Profiliniz güncellendi."].Value;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null) return NotFound();

        if (!ModelState.IsValid)
            return View(nameof(Index), new ProfilePageViewModel { Profile = ToProfile(user), ChangePassword = model });

        var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);
            return View(nameof(Index), new ProfilePageViewModel { Profile = ToProfile(user), ChangePassword = model });
        }

        await _signInManager.RefreshSignInAsync(user);
        TempData["Success"] = _t["Şifreniz güncellendi."].Value;
        return RedirectToAction(nameof(Index));
    }

    private static ProfileViewModel ToProfile(ApplicationUser user) =>
        new() { FullName = user.FullName ?? "", Email = user.Email ?? "" };

    private static ProfilePageViewModel BuildPage(ApplicationUser user) =>
        new() { Profile = ToProfile(user) };
}
