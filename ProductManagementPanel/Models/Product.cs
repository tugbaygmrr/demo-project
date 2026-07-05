using System.ComponentModel.DataAnnotations;

namespace ProductManagementPanel.Models;

/// <summary>
/// Core domain entity. Includes audit columns (CreatedAt/By, UpdatedAt/By)
/// and a soft-delete flag so records are never physically removed — this
/// keeps history intact and lets the audit log stay referentially meaningful.
/// </summary>
public class Product
{
    public int Id { get; set; }

    [Required]
    [StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    [Range(0.01, 1_000_000)]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue)]
    public int StockQuantity { get; set; }

    [Required]
    [StringLength(100)]
    public string Category { get; set; } = string.Empty;

    // Optional supplier relationship (who provides this product).
    public int? SupplierId { get; set; }
    public Supplier? Supplier { get; set; }

    // --- Audit / soft-delete metadata ---
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    [StringLength(256)]
    public string? CreatedBy { get; set; }

    [StringLength(256)]
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
}
