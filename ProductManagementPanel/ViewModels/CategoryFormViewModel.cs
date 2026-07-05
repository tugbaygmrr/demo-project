using System.ComponentModel.DataAnnotations;

namespace ProductManagementPanel.ViewModels;

public class CategoryFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Lütfen bir kategori adı girin.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Ad 2 ile 100 karakter arasında olmalıdır.")]
    [Display(Name = "Kategori Adı")]
    public string Name { get; set; } = string.Empty;

    [StringLength(300, ErrorMessage = "Açıklama en fazla 300 karakter olabilir.")]
    [Display(Name = "Açıklama")]
    public string? Description { get; set; }
}

/// <summary>Row model for the category list: the category plus how many products use it.</summary>
public class CategoryListItem
{
    public Models.Category Category { get; set; } = default!;
    public int ProductCount { get; set; }
}
