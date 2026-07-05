using System.ComponentModel.DataAnnotations;
using ProductManagementPanel.Models;

namespace ProductManagementPanel.ViewModels;

public class StockMovementFormViewModel
{
    [Required(ErrorMessage = "Lütfen bir ürün seçin.")]
    [Display(Name = "Ürün")]
    public int ProductId { get; set; }

    [Required]
    [Display(Name = "Hareket Türü")]
    public StockMovementType Type { get; set; } = StockMovementType.In;

    [Required(ErrorMessage = "Lütfen bir miktar girin.")]
    [Range(1, int.MaxValue, ErrorMessage = "Miktar 0'dan büyük olmalıdır.")]
    [Display(Name = "Miktar")]
    public int Quantity { get; set; }

    [StringLength(300)]
    [Display(Name = "Not")]
    public string? Note { get; set; }
}
