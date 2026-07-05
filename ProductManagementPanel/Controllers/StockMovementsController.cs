using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using ProductManagementPanel.Resources;
using ProductManagementPanel.Services;
using ProductManagementPanel.ViewModels;

namespace ProductManagementPanel.Controllers;

[Authorize]
public class StockMovementsController : Controller
{
    private readonly IStockMovementService _movements;
    private readonly IProductService _products;
    private readonly IStringLocalizer<SharedResource> _t;

    public StockMovementsController(
        IStockMovementService movements,
        IProductService products,
        IStringLocalizer<SharedResource> t)
    {
        _movements = movements;
        _products = products;
        _t = t;
    }

    public async Task<IActionResult> Index(int page = 1)
    {
        var model = await _movements.GetAllAsync(page < 1 ? 1 : page, pageSize: 15);
        return View(model);
    }

    public async Task<IActionResult> Create(int? productId)
    {
        await PopulateProductsAsync();
        return View(new StockMovementFormViewModel { ProductId = productId ?? 0 });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(StockMovementFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await PopulateProductsAsync();
            return View(model);
        }

        var (ok, error) = await _movements.CreateAsync(model);
        if (!ok)
        {
            ModelState.AddModelError(string.Empty, _t[error!]);
            await PopulateProductsAsync();
            return View(model);
        }

        TempData["Success"] = _t["Stok hareketi kaydedildi."].Value;
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateProductsAsync() =>
        ViewBag.Products = await _products.GetAllForExportAsync(null, null);
}
