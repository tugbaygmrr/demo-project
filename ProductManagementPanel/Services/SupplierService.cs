using Microsoft.EntityFrameworkCore;
using ProductManagementPanel.Models;
using ProductManagementPanel.Repositories;
using ProductManagementPanel.ViewModels;

namespace ProductManagementPanel.Services;

/// <summary>
/// Manages supplier master data. Products link to a supplier by FK, so the
/// list shows how many products each supplier provides.
/// </summary>
public class SupplierService : ISupplierService
{
    private readonly IRepository<Supplier> _suppliers;
    private readonly IRepository<Product> _products;
    private readonly ICurrentUserService _currentUser;
    private readonly IAuditService _audit;

    public SupplierService(
        IRepository<Supplier> suppliers,
        IRepository<Product> products,
        ICurrentUserService currentUser,
        IAuditService audit)
    {
        _suppliers = suppliers;
        _products = products;
        _currentUser = currentUser;
        _audit = audit;
    }

    public async Task<List<Supplier>> GetForDropdownAsync() =>
        await _suppliers.Query().OrderBy(s => s.Name).ToListAsync();

    public async Task<List<SupplierListItem>> GetListAsync()
    {
        var suppliers = await _suppliers.Query().OrderBy(s => s.Name).ToListAsync();

        var counts = await _products.Query()
            .Where(p => p.SupplierId != null)
            .GroupBy(p => p.SupplierId!.Value)
            .Select(g => new { SupplierId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.SupplierId, x => x.Count);

        return suppliers.Select(s => new SupplierListItem
        {
            Supplier = s,
            ProductCount = counts.TryGetValue(s.Id, out var n) ? n : 0
        }).ToList();
    }

    public async Task<SupplierFormViewModel?> GetForEditAsync(int id)
    {
        var s = await _suppliers.GetByIdAsync(id);
        return s is null || s.IsDeleted ? null : new SupplierFormViewModel
        {
            Id = s.Id,
            Name = s.Name,
            ContactName = s.ContactName,
            Email = s.Email,
            Phone = s.Phone,
            Address = s.Address
        };
    }

    public async Task<Supplier> CreateAsync(SupplierFormViewModel model)
    {
        var supplier = new Supplier
        {
            Name = model.Name.Trim(),
            ContactName = model.ContactName?.Trim(),
            Email = model.Email?.Trim(),
            Phone = model.Phone?.Trim(),
            Address = model.Address?.Trim(),
            CreatedAt = DateTime.UtcNow,
            CreatedBy = _currentUser.Email
        };

        await _suppliers.AddAsync(supplier);
        await _suppliers.SaveChangesAsync();

        await _audit.LogAsync(AuditActions.SupplierCreated, nameof(Supplier), supplier.Id.ToString(),
            $"'{supplier.Name}' tedarikçisi oluşturuldu.");
        return supplier;
    }

    public async Task<bool> UpdateAsync(SupplierFormViewModel model)
    {
        var supplier = await _suppliers.GetByIdAsync(model.Id);
        if (supplier is null || supplier.IsDeleted) return false;

        supplier.Name = model.Name.Trim();
        supplier.ContactName = model.ContactName?.Trim();
        supplier.Email = model.Email?.Trim();
        supplier.Phone = model.Phone?.Trim();
        supplier.Address = model.Address?.Trim();
        supplier.UpdatedAt = DateTime.UtcNow;

        _suppliers.Update(supplier);
        await _suppliers.SaveChangesAsync();

        await _audit.LogAsync(AuditActions.SupplierUpdated, nameof(Supplier), supplier.Id.ToString(),
            $"'{supplier.Name}' güncellendi.");
        return true;
    }

    public async Task<bool> SoftDeleteAsync(int id)
    {
        var supplier = await _suppliers.GetByIdAsync(id);
        if (supplier is null || supplier.IsDeleted) return false;

        supplier.IsDeleted = true;
        _suppliers.Update(supplier);
        await _suppliers.SaveChangesAsync();

        await _audit.LogAsync(AuditActions.SupplierDeleted, nameof(Supplier), supplier.Id.ToString(),
            $"'{supplier.Name}' tedarikçisi silindi.");
        return true;
    }
}
