using ProductManagementPanel.Models;

namespace ProductManagementPanel.ViewModels;

/// <summary>
/// Aggregated read-model for the dashboard. Pre-computing everything in the
/// service keeps the view dumb (no LINQ in Razor).
/// </summary>
public class DashboardViewModel
{
    public int TotalProducts { get; set; }
    public int TotalCategories { get; set; }
    public int TotalStock { get; set; }
    public decimal TotalInventoryValue { get; set; }
    public int OutOfStockCount { get; set; }

    public List<Product> RecentProducts { get; set; } = new();

    /// <summary>Products at or below the low-stock threshold (out-of-stock first).</summary>
    public List<Product> LowStockProducts { get; set; } = new();
    public int LowStockThreshold { get; set; }

    // Chart series (labels + values kept parallel for easy JSON serialization).
    public List<CategoryCount> ProductsByCategory { get; set; } = new();
    public List<CategoryCount> StockByCategory { get; set; } = new();
}

public class CategoryCount
{
    public string Category { get; set; } = string.Empty;
    public int Count { get; set; }
}
