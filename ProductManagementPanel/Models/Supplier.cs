using System.ComponentModel.DataAnnotations;

namespace ProductManagementPanel.Models;

/// <summary>
/// A supplier/vendor that provides products. Products optionally reference a
/// supplier by FK (Product.SupplierId). Soft-deleted like the other entities.
/// </summary>
public class Supplier
{
    public int Id { get; set; }

    [Required]
    [StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [StringLength(100)]
    public string? ContactName { get; set; }

    [StringLength(256)]
    [EmailAddress]
    public string? Email { get; set; }

    [StringLength(30)]
    public string? Phone { get; set; }

    [StringLength(300)]
    public string? Address { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    [StringLength(256)]
    public string? CreatedBy { get; set; }

    public bool IsDeleted { get; set; }
}
