using Microsoft.AspNetCore.Mvc;
using ProductManagementPanel.Models;
using ProductManagementPanel.Services;

namespace ProductManagementPanel.ViewComponents;

/// <summary>
/// Renders the navbar stock-alert bell: products at or below the low-stock
/// threshold, out-of-stock first. Kept as a view component so the layout
/// stays free of data-access logic.
/// </summary>
public class StockAlertsViewComponent : ViewComponent
{
    private readonly IProductService _productService;

    public StockAlertsViewComponent(IProductService productService)
    {
        _productService = productService;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var lowStock = await _productService.GetLowStockAsync(StockSettings.LowStockThreshold);
        return View(lowStock);
    }
}
