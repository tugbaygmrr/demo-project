using ProductManagementPanel.Models;
using ProductManagementPanel.ViewModels;

namespace ProductManagementPanel.Services;

public interface ISupplierService
{
    /// <summary>Active suppliers (id + name) for product dropdowns.</summary>
    Task<List<Supplier>> GetForDropdownAsync();

    Task<List<SupplierListItem>> GetListAsync();
    Task<SupplierFormViewModel?> GetForEditAsync(int id);
    Task<Supplier> CreateAsync(SupplierFormViewModel model);
    Task<bool> UpdateAsync(SupplierFormViewModel model);
    Task<bool> SoftDeleteAsync(int id);
}
