using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using ProductManagementPanel.Resources;
using ProductManagementPanel.Services;
using ProductManagementPanel.ViewModels;

namespace ProductManagementPanel.Controllers;

/// <summary>
/// Category master-data management. Available to any authenticated user so
/// they can define the categories that drive the product dropdowns/filters.
/// </summary>
[Authorize]
public class CategoriesController : Controller
{
    private readonly ICategoryService _categoryService;
    private readonly IStringLocalizer<SharedResource> _t;

    public CategoriesController(ICategoryService categoryService, IStringLocalizer<SharedResource> t)
    {
        _categoryService = categoryService;
        _t = t;
    }

    public async Task<IActionResult> Index()
    {
        var list = await _categoryService.GetListAsync();
        return View(list);
    }

    public IActionResult Create() => View(new CategoryFormViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryFormViewModel model)
    {
        if (await _categoryService.NameExistsAsync(model.Name))
            ModelState.AddModelError(nameof(model.Name), _t["Bu kategori adı zaten mevcut."]);

        if (!ModelState.IsValid) return View(model);

        await _categoryService.CreateAsync(model);
        TempData["Success"] = _t["\"{0}\" kategorisi oluşturuldu.", model.Name].Value;
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var model = await _categoryService.GetForEditAsync(id);
        if (model is null) return NotFound();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CategoryFormViewModel model)
    {
        if (id != model.Id) return BadRequest();

        if (await _categoryService.NameExistsAsync(model.Name, excludeId: id))
            ModelState.AddModelError(nameof(model.Name), _t["Bu kategori adı zaten mevcut."]);

        if (!ModelState.IsValid) return View(model);

        var updated = await _categoryService.UpdateAsync(model);
        if (!updated) return NotFound();

        TempData["Success"] = _t["\"{0}\" kategorisi güncellendi.", model.Name].Value;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _categoryService.SoftDeleteAsync(id);
        TempData[deleted ? "Success" : "Error"] = (deleted ? _t["Kategori silindi."] : _t["Kategori bulunamadı."]).Value;
        return RedirectToAction(nameof(Index));
    }
}
