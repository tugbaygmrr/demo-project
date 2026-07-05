using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductManagementPanel.ViewModels;

namespace ProductManagementPanel.Controllers;

public class HomeController : Controller
{
    // Root: send authenticated users to the dashboard, others to login.
    public IActionResult Index()
    {
        if (User.Identity?.IsAuthenticated ?? false)
            return RedirectToAction("Index", "Dashboard");
        return RedirectToAction("Login", "Account");
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error(int? statusCode = null)
    {
        var model = new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier,
            StatusCode = statusCode ?? 500,
            Message = statusCode == 404
                ? "Aradığınız sayfa bulunamadı."
                : "İsteğiniz işlenirken bir hata oluştu."
        };
        return View(model);
    }
}
