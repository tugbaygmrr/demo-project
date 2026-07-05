using System.ComponentModel.DataAnnotations;

namespace ProductManagementPanel.ViewModels;

/// <summary>
/// Used for both Create and Edit. Only exposes the fields a user may set,
/// keeping audit columns (CreatedBy, IsDeleted, ...) out of model binding
/// to prevent over-posting.
/// </summary>
public class ProductFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Lütfen bir ürün adı girin.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "Ad 2 ile 150 karakter arasında olmalıdır.")]
    [Display(Name = "Ürün Adı")]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Açıklama en fazla 1000 karakter olabilir.")]
    [DataType(DataType.MultilineText)]
    [Display(Name = "Açıklama")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Lütfen bir fiyat girin.")]
    [Range(0.01, 1_000_000, ErrorMessage = "Fiyat 0'dan büyük olmalıdır.")]
    [DataType(DataType.Currency)]
    [Display(Name = "Fiyat")]
    public decimal Price { get; set; }

    [Required(ErrorMessage = "Lütfen stok miktarını girin.")]
    [Range(0, int.MaxValue, ErrorMessage = "Stok negatif olamaz.")]
    [Display(Name = "Stok Miktarı")]
    public int StockQuantity { get; set; }

    [Required(ErrorMessage = "Lütfen bir kategori seçin.")]
    [Display(Name = "Kategori")]
    public string Category { get; set; } = string.Empty;

    [Display(Name = "Tedarikçi")]
    public int? SupplierId { get; set; }
}
