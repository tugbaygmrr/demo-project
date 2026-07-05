using ProductManagementPanel.Models;
using ProductManagementPanel.ViewModels;

namespace ProductManagementPanel.Services;

public interface IStockMovementService
{
    Task<PaginatedList<StockMovement>> GetAllAsync(int page, int pageSize);
    Task<List<StockMovement>> GetForProductAsync(int productId, int take = 10);

    /// <summary>
    /// Records a stock movement and adjusts the product's stock.
    /// Returns a Turkish error key on failure (e.g. not enough stock).
    /// </summary>
    Task<(bool Ok, string? Error)> CreateAsync(StockMovementFormViewModel model);
}
