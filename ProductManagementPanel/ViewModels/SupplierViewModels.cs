using System.ComponentModel.DataAnnotations;

namespace ProductManagementPanel.ViewModels;

public class SupplierFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Lütfen tedarikçi adını girin.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "Ad 2 ile 150 karakter arasında olmalıdır.")]
    [Display(Name = "Tedarikçi Adı")]
    public string Name { get; set; } = string.Empty;

    [StringLength(100)]
    [Display(Name = "Yetkili Kişi")]
    public string? ContactName { get; set; }

    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
    [StringLength(256)]
    [Display(Name = "E-posta")]
    public string? Email { get; set; }

    [StringLength(30)]
    [Display(Name = "Telefon")]
    public string? Phone { get; set; }

    [StringLength(300)]
    [Display(Name = "Adres")]
    public string? Address { get; set; }
}

public class SupplierListItem
{
    public Models.Supplier Supplier { get; set; } = default!;
    public int ProductCount { get; set; }
}
