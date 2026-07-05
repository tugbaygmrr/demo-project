using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using ProductManagementPanel.Helpers;
using ProductManagementPanel.Resources;
using ProductManagementPanel.Services;
using ProductManagementPanel.ViewModels;

namespace ProductManagementPanel.Controllers;

/// <summary>
/// All actions require an authenticated user. The controller is intentionally
/// thin — validation aside, it delegates to IProductService.
/// </summary>
[Authorize]
public class ProductsController : Controller
{
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;
    private readonly ISupplierService _supplierService;
    private readonly IStockMovementService _stockMovements;
    private readonly IStringLocalizer<SharedResource> _t;

    public ProductsController(
        IProductService productService,
        ICategoryService categoryService,
        ISupplierService supplierService,
        IStockMovementService stockMovements,
        IStringLocalizer<SharedResource> t)
    {
        _productService = productService;
        _categoryService = categoryService;
        _supplierService = supplierService;
        _stockMovements = stockMovements;
        _t = t;
    }

    // Fills ViewBag.Categories / ViewBag.Suppliers for the create/edit dropdowns.
    private async Task PopulateCategoriesAsync()
    {
        ViewBag.Categories = await _categoryService.GetNamesAsync();
        ViewBag.Suppliers = await _supplierService.GetForDropdownAsync();
    }

    // GET: /Products
    public async Task<IActionResult> Index(
        string? search, string? category,
        string sortBy = "createdat", string sortDir = "desc",
        int page = 1, int pageSize = 8)
    {
        var options = new ProductQueryOptions
        {
            Search = search,
            Category = category,
            SortBy = sortBy,
            SortDir = sortDir,
            Page = page < 1 ? 1 : page,
            PageSize = pageSize
        };

        var model = await _productService.GetListAsync(options);
        return View(model);
    }

    // GET: /Products/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var product = await _productService.GetByIdAsync(id);
        if (product is null) return NotFound();
        ViewBag.RecentMovements = await _stockMovements.GetForProductAsync(id, 5);
        return View(product);
    }

    // GET: /Products/Create
    public async Task<IActionResult> Create()
    {
        await PopulateCategoriesAsync();
        return View(new ProductFormViewModel());
    }

    // POST: /Products/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await PopulateCategoriesAsync();
            return View(model);
        }

        await _productService.CreateAsync(model);
        TempData["Success"] = _t["\"{0}\" ürünü oluşturuldu.", model.Name].Value;
        return RedirectToAction(nameof(Index));
    }

    // GET: /Products/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _productService.GetForEditAsync(id);
        if (model is null) return NotFound();
        await PopulateCategoriesAsync();
        return View(model);
    }

    // POST: /Products/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ProductFormViewModel model)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid)
        {
            await PopulateCategoriesAsync();
            return View(model);
        }

        var updated = await _productService.UpdateAsync(model);
        if (!updated) return NotFound();

        TempData["Success"] = _t["\"{0}\" ürünü güncellendi.", model.Name].Value;
        return RedirectToAction(nameof(Index));
    }

    // POST: /Products/Delete/5  (soft delete, called from the SweetAlert confirm)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _productService.SoftDeleteAsync(id);
        if (deleted)
            TempData["Success"] = _t["Ürün silindi."].Value;
        else
            TempData["Error"] = _t["Ürün bulunamadı."].Value;

        return RedirectToAction(nameof(Index));
    }

    // GET: /Products/Export  (CSV)
    public async Task<IActionResult> Export(string? search, string? category)
    {
        var products = await _productService.GetAllForExportAsync(search, category);
        var bytes = CsvExportHelper.ExportProducts(products);
        var fileName = $"products_{DateTime.UtcNow:yyyyMMdd_HHmm}.csv";
        return File(bytes, "text/csv", fileName);
    }

    private const string XlsxMime = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

    // GET: /Products/ExportExcel  (.xlsx)
    public async Task<IActionResult> ExportExcel(string? search, string? category)
    {
        var products = await _productService.GetAllForExportAsync(search, category);
        var bytes = ExcelHelper.ExportProducts(products);
        return File(bytes, XlsxMime, $"products_{DateTime.UtcNow:yyyyMMdd_HHmm}.xlsx");
    }

    // GET: /Products/Template  (empty .xlsx for import)
    public IActionResult Template() =>
        File(ExcelHelper.BuildTemplate(), XlsxMime, "products_template.xlsx");

    // GET: /Products/Import
    public IActionResult Import() => View();

    // POST: /Products/Import
    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(5_000_000)]
    public async Task<IActionResult> Import(IFormFile? file)
    {
        if (file is null || file.Length == 0)
        {
            TempData["Error"] = _t["Lütfen bir Excel dosyası seçin."].Value;
            return RedirectToAction(nameof(Import));
        }
        if (!file.FileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
        {
            TempData["Error"] = _t["Yalnızca .xlsx dosyaları desteklenir."].Value;
            return RedirectToAction(nameof(Import));
        }

        List<ProductFormViewModel> rows;
        List<string> errors;
        try
        {
            using var stream = file.OpenReadStream();
            rows = ExcelHelper.ParseProducts(stream, out errors);
        }
        catch
        {
            TempData["Error"] = _t["Dosya okunamadı. Geçerli bir Excel dosyası mı?"].Value;
            return RedirectToAction(nameof(Import));
        }

        var imported = 0;
        if (rows.Count > 0)
        {
            foreach (var category in rows.Select(r => r.Category).Distinct())
                await _categoryService.EnsureExistsAsync(category);
            imported = await _productService.CreateManyAsync(rows);
        }

        ViewBag.Imported = imported;
        ViewBag.Errors = errors;
        if (imported > 0)
            TempData["Success"] = _t["{0} ürün içe aktarıldı.", imported].Value;
        return View();
    }
}
