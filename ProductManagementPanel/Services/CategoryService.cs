using Microsoft.EntityFrameworkCore;
using ProductManagementPanel.Models;
using ProductManagementPanel.Repositories;
using ProductManagementPanel.ViewModels;

namespace ProductManagementPanel.Services;

/// <summary>
/// Manages the category master data. Products store their category as a name
/// string, so this service is the single source of truth for the dropdowns
/// and filters shown across the product screens.
/// </summary>
public class CategoryService : ICategoryService
{
    private readonly IRepository<Category> _categories;
    private readonly IRepository<Product> _products;
    private readonly ICurrentUserService _currentUser;
    private readonly IAuditService _audit;

    public CategoryService(
        IRepository<Category> categories,
        IRepository<Product> products,
        ICurrentUserService currentUser,
        IAuditService audit)
    {
        _categories = categories;
        _products = products;
        _currentUser = currentUser;
        _audit = audit;
    }

    public async Task<List<string>> GetNamesAsync() =>
        await _categories.Query().OrderBy(c => c.Name).Select(c => c.Name).ToListAsync();

    public async Task<List<CategoryListItem>> GetListAsync()
    {
        var categories = await _categories.Query().OrderBy(c => c.Name).ToListAsync();

        // One grouped query for product counts by category name.
        var counts = await _products.Query()
            .GroupBy(p => p.Category)
            .Select(g => new { Name = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Name, x => x.Count);

        return categories
            .Select(c => new CategoryListItem
            {
                Category = c,
                ProductCount = counts.TryGetValue(c.Name, out var n) ? n : 0
            })
            .ToList();
    }

    public async Task<CategoryFormViewModel?> GetForEditAsync(int id)
    {
        var c = await _categories.GetByIdAsync(id);
        return c is null || c.IsDeleted
            ? null
            : new CategoryFormViewModel { Id = c.Id, Name = c.Name, Description = c.Description };
    }

    public async Task<bool> NameExistsAsync(string name, int? excludeId = null) =>
        await _categories.Query()
            .AnyAsync(c => c.Name.ToLower() == name.ToLower() && (excludeId == null || c.Id != excludeId));

    public async Task<Category> CreateAsync(CategoryFormViewModel model)
    {
        var category = new Category
        {
            Name = model.Name.Trim(),
            Description = model.Description?.Trim(),
            CreatedAt = DateTime.UtcNow,
            CreatedBy = _currentUser.Email
        };

        await _categories.AddAsync(category);
        await _categories.SaveChangesAsync();

        await _audit.LogAsync(AuditActions.CategoryCreated, nameof(Category), category.Id.ToString(),
            $"'{category.Name}' kategorisi oluşturuldu.");
        return category;
    }

    public async Task<bool> UpdateAsync(CategoryFormViewModel model)
    {
        var category = await _categories.GetByIdAsync(model.Id);
        if (category is null || category.IsDeleted) return false;

        var oldName = category.Name;
        category.Name = model.Name.Trim();
        category.Description = model.Description?.Trim();
        category.UpdatedAt = DateTime.UtcNow;

        // Keep existing products in sync when a category is renamed.
        if (!string.Equals(oldName, category.Name, StringComparison.Ordinal))
        {
            var affected = await _products.Query().IgnoreQueryFilters()
                .Where(p => p.Category == oldName).ToListAsync();
            foreach (var p in affected) p.Category = category.Name;
        }

        _categories.Update(category);
        await _categories.SaveChangesAsync();

        await _audit.LogAsync(AuditActions.CategoryUpdated, nameof(Category), category.Id.ToString(),
            $"'{oldName}' → '{category.Name}' olarak güncellendi.");
        return true;
    }

    public async Task<bool> SoftDeleteAsync(int id)
    {
        var category = await _categories.GetByIdAsync(id);
        if (category is null || category.IsDeleted) return false;

        category.IsDeleted = true;
        _categories.Update(category);
        await _categories.SaveChangesAsync();

        await _audit.LogAsync(AuditActions.CategoryDeleted, nameof(Category), category.Id.ToString(),
            $"'{category.Name}' kategorisi silindi.");
        return true;
    }

    public async Task EnsureExistsAsync(string name)
    {
        name = name.Trim();
        if (string.IsNullOrEmpty(name)) return;
        if (await NameExistsAsync(name)) return;

        await _categories.AddAsync(new Category
        {
            Name = name,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = _currentUser.Email
        });
        await _categories.SaveChangesAsync();
    }
}
