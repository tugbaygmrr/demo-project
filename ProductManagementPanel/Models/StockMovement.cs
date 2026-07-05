using System.ComponentModel.DataAnnotations;

namespace ProductManagementPanel.Models;

public enum StockMovementType
{
    In = 1,   // Giriş
    Out = 2   // Çıkış
}

/// <summary>
/// An immutable record of a single stock in/out for a product. Creating one
/// adjusts the product's <see cref="Product.StockQuantity"/> and stores the
/// resulting level (<see cref="StockAfter"/>) so history reads are exact.
/// </summary>
public class StockMovement
{
    public int Id { get; set; }

    public int ProductId { get; set; }
    public Product? Product { get; set; }

    public StockMovementType Type { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }

    /// <summary>Stock level right after this movement was applied.</summary>
    public int StockAfter { get; set; }

    [StringLength(300)]
    public string? Note { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [StringLength(256)]
    public string? CreatedBy { get; set; }
}
