using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using ProductManagementPanel.Resources;
using ProductManagementPanel.Services;
using ProductManagementPanel.ViewModels;

namespace ProductManagementPanel.Controllers;

[Authorize]
public class SuppliersController : Controller
{
    private readonly ISupplierService _suppliers;
    private readonly IStringLocalizer<SharedResource> _t;

    public SuppliersController(ISupplierService suppliers, IStringLocalizer<SharedResource> t)
    {
        _suppliers = suppliers;
        _t = t;
    }

    public async Task<IActionResult> Index() => View(await _suppliers.GetListAsync());

    public IActionResult Create() => View(new SupplierFormViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SupplierFormViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        await _suppliers.CreateAsync(model);
        TempData["Success"] = _t["\"{0}\" tedarikçisi oluşturuldu.", model.Name].Value;
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var model = await _suppliers.GetForEditAsync(id);
        if (model is null) return NotFound();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, SupplierFormViewModel model)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid) return View(model);

        var updated = await _suppliers.UpdateAsync(model);
        if (!updated) return NotFound();

        TempData["Success"] = _t["\"{0}\" tedarikçisi güncellendi.", model.Name].Value;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _suppliers.SoftDeleteAsync(id);
        TempData[deleted ? "Success" : "Error"] =
            (deleted ? _t["Tedarikçi silindi."] : _t["Tedarikçi bulunamadı."]).Value;
        return RedirectToAction(nameof(Index));
    }
}
