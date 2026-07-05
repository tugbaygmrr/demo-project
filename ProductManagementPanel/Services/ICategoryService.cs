using ProductManagementPanel.Models;
using ProductManagementPanel.ViewModels;

namespace ProductManagementPanel.Services;

public interface ICategoryService
{
    /// <summary>Active category names for product dropdowns / filters (alphabetical).</summary>
    Task<List<string>> GetNamesAsync();

    /// <summary>Categories with the number of products using each (for the admin list).</summary>
    Task<List<CategoryListItem>> GetListAsync();

    Task<CategoryFormViewModel?> GetForEditAsync(int id);
    Task<bool> NameExistsAsync(string name, int? excludeId = null);
    Task<Category> CreateAsync(CategoryFormViewModel model);
    Task<bool> UpdateAsync(CategoryFormViewModel model);
    Task<bool> SoftDeleteAsync(int id);

    /// <summary>Creates the category if it doesn't exist yet (used by Excel import).</summary>
    Task EnsureExistsAsync(string name);
}
