using Microsoft.EntityFrameworkCore;
using ProductManagementPanel.Models;
using ProductManagementPanel.Repositories;
using ProductManagementPanel.ViewModels;

namespace ProductManagementPanel.Services;

/// <summary>
/// Records stock in/out movements and keeps the product's stock level in sync.
/// A stock-out can never exceed the current stock.
/// </summary>
public class StockMovementService : IStockMovementService
{
    private readonly IRepository<StockMovement> _movements;
    private readonly IRepository<Product> _products;
    private readonly ICurrentUserService _currentUser;
    private readonly IAuditService _audit;

    public StockMovementService(
        IRepository<StockMovement> movements,
        IRepository<Product> products,
        ICurrentUserService currentUser,
        IAuditService audit)
    {
        _movements = movements;
        _products = products;
        _currentUser = currentUser;
        _audit = audit;
    }

    public async Task<PaginatedList<StockMovement>> GetAllAsync(int page, int pageSize)
    {
        var query = _movements.Query()
            .Include(m => m.Product)
            .OrderByDescending(m => m.CreatedAt);
        return await PaginatedList<StockMovement>.CreateAsync(query, page, pageSize);
    }

    public async Task<List<StockMovement>> GetForProductAsync(int productId, int take = 10) =>
        await _movements.Query()
            .Where(m => m.ProductId == productId)
            .OrderByDescending(m => m.CreatedAt)
            .Take(take)
            .ToListAsync();

    public async Task<(bool Ok, string? Error)> CreateAsync(StockMovementFormViewModel model)
    {
        if (model.Quantity <= 0)
            return (false, "Miktar 0'dan büyük olmalıdır.");

        var product = await _products.Query().FirstOrDefaultAsync(p => p.Id == model.ProductId);
        if (product is null)
            return (false, "Ürün bulunamadı.");

        if (model.Type == StockMovementType.Out && model.Quantity > product.StockQuantity)
            return (false, "Çıkış miktarı mevcut stoktan fazla olamaz.");

        // Apply to the product's stock.
        product.StockQuantity += model.Type == StockMovementType.In ? model.Quantity : -model.Quantity;
        product.UpdatedAt = DateTime.UtcNow;
        product.UpdatedBy = _currentUser.Email;
        _products.Update(product);

        var movement = new StockMovement
        {
            ProductId = product.Id,
            Type = model.Type,
            Quantity = model.Quantity,
            StockAfter = product.StockQuantity,
            Note = model.Note?.Trim(),
            CreatedAt = DateTime.UtcNow,
            CreatedBy = _currentUser.Email
        };
        await _movements.AddAsync(movement);
        await _movements.SaveChangesAsync();

        var action = model.Type == StockMovementType.In ? AuditActions.StockIn : AuditActions.StockOut;
        await _audit.LogAsync(action, nameof(Product), product.Id.ToString(),
            $"'{product.Name}': {(model.Type == StockMovementType.In ? "+" : "-")}{model.Quantity} → {product.StockQuantity}.");

        return (true, null);
    }
}
