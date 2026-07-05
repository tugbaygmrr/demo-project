using ProductManagementPanel.Models;
using ProductManagementPanel.ViewModels;

namespace ProductManagementPanel.Services;

public interface IProductService
{
    Task<ProductListViewModel> GetListAsync(ProductQueryOptions options);
    Task<Product?> GetByIdAsync(int id);
    Task<ProductFormViewModel?> GetForEditAsync(int id);
    Task<Product> CreateAsync(ProductFormViewModel model);
    Task<bool> UpdateAsync(ProductFormViewModel model);
    Task<bool> SoftDeleteAsync(int id);

    /// <summary>Returns all non-deleted products (optionally filtered) for CSV/Excel export.</summary>
    Task<List<Product>> GetAllForExportAsync(string? search, string? category);

    /// <summary>Products at or below the low-stock threshold (most critical first).</summary>
    Task<List<Product>> GetLowStockAsync(int threshold);

    /// <summary>Bulk-inserts products (used by Excel import). Returns the inserted count.</summary>
    Task<int> CreateManyAsync(IEnumerable<ProductFormViewModel> models);
}
