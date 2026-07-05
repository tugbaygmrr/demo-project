using System.ComponentModel.DataAnnotations;

namespace ProductManagementPanel.Models;

/// <summary>
/// Master data: a product category defined by users. Products reference a
/// category by its <see cref="Name"/> (kept as a string on Product), so the
/// category list drives the dropdowns/filters without a hard FK migration of
/// existing product rows. Soft-deleted like products.
/// </summary>
public class Category
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    [StringLength(256)]
    public string? CreatedBy { get; set; }

    public bool IsDeleted { get; set; }
}
