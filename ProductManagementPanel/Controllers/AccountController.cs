using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Localization;
using ProductManagementPanel.Models;
using ProductManagementPanel.Resources;
using ProductManagementPanel.Services;
using ProductManagementPanel.ViewModels;

namespace ProductManagementPanel.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IAuditService _audit;
    private readonly IConfiguration _config;
    private readonly IStringLocalizer<SharedResource> _t;
    private readonly IWebHostEnvironment _env;
    private readonly ILogger<AccountController> _logger;

    public AccountController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IAuditService audit,
        IConfiguration config,
        IStringLocalizer<SharedResource> t,
        IWebHostEnvironment env,
        ILogger<AccountController> logger)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _audit = audit;
        _config = config;
        _t = t;
        _env = env;
        _logger = logger;
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Register()
    {
        if (_signInManager.IsSignedIn(User)) return RedirectToAction("Index", "Dashboard");
        return View();
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var user = new ApplicationUser
        {
            UserName = model.Email,
            Email = model.Email,
            FullName = model.FullName,
            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(user, model.Password);
        if (result.Succeeded)
        {
            // New self-registered users get the least-privileged role by default.
            await _userManager.AddToRoleAsync(user, Roles.User);
            await _signInManager.SignInAsync(user, isPersistent: false);
            _logger.LogInformation("New user registered: {Email}", model.Email);

            TempData["Success"] = _t["Hoş geldiniz! Hesabınız oluşturuldu."].Value;
            return RedirectToAction("Index", "Dashboard");
        }

        foreach (var error in result.Errors)
            ModelState.AddModelError(string.Empty, error.Description);

        return View(model);
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        if (_signInManager.IsSignedIn(User)) return RedirectToAction("Index", "Dashboard");
        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await _signInManager.PasswordSignInAsync(
            model.Email, model.Password, model.RememberMe, lockoutOnFailure: true);

        if (result.Succeeded)
        {
            // Track last login for the profile / audit trail.
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user is not null)
            {
                user.LastLoginAt = DateTime.UtcNow;
                await _userManager.UpdateAsync(user);
            }

            await _audit.LogAsync(AuditActions.UserLogin, "User", user?.Id, $"{model.Email} giriş yaptı.");
            _logger.LogInformation("User {Email} logged in", model.Email);

            TempData["Success"] = _t["Başarıyla giriş yaptınız."].Value;
            return RedirectToLocal(model.ReturnUrl);
        }

        if (result.IsLockedOut)
            ModelState.AddModelError(string.Empty, _t["Çok sayıda hatalı deneme nedeniyle hesap kilitlendi. Lütfen daha sonra tekrar deneyin."]);
        else
            ModelState.AddModelError(string.Empty, _t["E-posta veya şifre hatalı."]);

        return View(model);
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        var email = User.Identity?.Name;
        await _audit.LogAsync(AuditActions.UserLogout, "User", null, $"{email} çıkış yaptı.");
        await _signInManager.SignOutAsync();
        _logger.LogInformation("User {Email} logged out", email);

        TempData["Success"] = _t["Çıkış yapıldı."].Value;
        return RedirectToAction(nameof(Login));
    }

    // One-click login as the seeded demo administrator (for quick demos).
    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DemoLogin()
    {
        // One-click admin login is a convenience for demos only — never in production.
        if (!_env.IsDevelopment())
            return NotFound();

        var email = _config["SeedAdmin:Email"] ?? "admin@productpanel.com";
        var user = await _userManager.FindByEmailAsync(email);
        if (user is null)
        {
            TempData["Error"] = _t["Demo hesabı bulunamadı."].Value;
            return RedirectToAction(nameof(Login));
        }

        await _signInManager.SignInAsync(user, isPersistent: false);
        user.LastLoginAt = DateTime.UtcNow;
        await _userManager.UpdateAsync(user);
        await _audit.LogAsync(AuditActions.UserLogin, "User", user.Id, $"{email} demo olarak giriş yaptı.");

        TempData["Success"] = _t["Demo yönetici olarak giriş yapıldı."].Value;
        return RedirectToAction("Index", "Dashboard");
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult ForgotPassword() => View(new ForgotPasswordViewModel());

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user is not null)
        {
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            // Base64Url-encode the token so it survives being carried through the
            // form/URL without any characters (+, /, =) being mangled.
            var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

            // No SMTP is configured in this demo, so instead of emailing the link
            // we carry the reset token straight to the reset screen.
            TempData["ResetEmail"] = model.Email;
            TempData["ResetToken"] = encodedToken;
            TempData["Info"] = _t["Demo modu: e-posta gönderimi yapılandırılmadığı için sıfırlama ekranına yönlendirildiniz."].Value;
            return RedirectToAction(nameof(ResetPassword));
        }

        // Do not reveal whether the account exists.
        TempData["Info"] = _t["Bu e-posta kayıtlıysa bir şifre sıfırlama bağlantısı oluşturuldu."].Value;
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult ResetPassword()
    {
        var email = TempData["ResetEmail"] as string;
        var token = TempData["ResetToken"] as string;

        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(token))
        {
            TempData["Error"] = _t["Geçersiz veya süresi dolmuş sıfırlama isteği."].Value;
            return RedirectToAction(nameof(ForgotPassword));
        }

        return View(new ResetPasswordViewModel { Email = email, Token = token });
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user is null)
        {
            // Don't reveal non-existence.
            TempData["Success"] = _t["Şifreniz güncellendi. Giriş yapabilirsiniz."].Value;
            return RedirectToAction(nameof(Login));
        }

        // Reverse the Base64Url encoding applied when the token was issued.
        string decodedToken;
        try
        {
            decodedToken = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(model.Token));
        }
        catch (FormatException)
        {
            ModelState.AddModelError(string.Empty, _t["Geçersiz sıfırlama bağlantısı."]);
            return View(model);
        }

        var result = await _userManager.ResetPasswordAsync(user, decodedToken, model.Password);
        if (result.Succeeded)
        {
            _logger.LogInformation("Password reset for {Email}", model.Email);
            TempData["Success"] = _t["Şifreniz başarıyla güncellendi. Yeni şifrenizle giriş yapabilirsiniz."].Value;
            return RedirectToAction(nameof(Login));
        }

        foreach (var error in result.Errors)
            ModelState.AddModelError(string.Empty, error.Description);

        return View(model);
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult AccessDenied() => View();

    private IActionResult RedirectToLocal(string? returnUrl)
    {
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);
        return RedirectToAction("Index", "Dashboard");
    }
}
