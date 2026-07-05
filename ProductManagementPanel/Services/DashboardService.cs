using Microsoft.EntityFrameworkCore;
using ProductManagementPanel.Models;
using ProductManagementPanel.Repositories;
using ProductManagementPanel.ViewModels;

namespace ProductManagementPanel.Services;

/// <inheritdoc />
public class DashboardService : IDashboardService
{
    // Products with stock below this are considered "low" (matches the list badge).
    private const int LowStockThreshold = 20;

    private readonly IRepository<Product> _repository;

    public DashboardService(IRepository<Product> repository)
    {
        _repository = repository;
    }

    public async Task<DashboardViewModel> GetDashboardAsync()
    {
        var query = _repository.Query(); // soft-deleted excluded by global filter

        // Group once in the database, then shape into chart series in memory.
        var byCategory = await query
            .GroupBy(p => p.Category)
            .Select(g => new { Category = g.Key, Count = g.Count(), Stock = g.Sum(p => p.StockQuantity) })
            .ToListAsync();

        var recent = await query
            .OrderByDescending(p => p.CreatedAt)
            .Take(5)
            .ToListAsync();

        // Low stock: most critical (lowest / out-of-stock) first.
        var lowStock = await query
            .Where(p => p.StockQuantity < LowStockThreshold)
            .OrderBy(p => p.StockQuantity)
            .Take(6)
            .ToListAsync();

        return new DashboardViewModel
        {
            TotalProducts = byCategory.Sum(x => x.Count),
            TotalCategories = byCategory.Count,
            TotalStock = byCategory.Sum(x => x.Stock),
            TotalInventoryValue = await query.SumAsync(p => p.Price * p.StockQuantity),
            OutOfStockCount = await query.CountAsync(p => p.StockQuantity == 0),
            RecentProducts = recent,
            LowStockProducts = lowStock,
            LowStockThreshold = LowStockThreshold,
            ProductsByCategory = byCategory
                .OrderByDescending(x => x.Count)
                .Select(x => new CategoryCount { Category = x.Category, Count = x.Count })
                .ToList(),
            StockByCategory = byCategory
                .OrderByDescending(x => x.Stock)
                .Select(x => new CategoryCount { Category = x.Category, Count = x.Stock })
                .ToList()
        };
    }
}
