using System.ComponentModel.DataAnnotations;

namespace Shop.ViewModels;

public class EditProductVm
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Имя")]
    public string Name { get; set; } = null!;

    [Required]
    [Display(Name = "Категория товара")]
    public string Type { get; set; } = null!;

    [Required]
    [Display(Name = "Описание")]
    [StringLength(200)]
    public string Description { get; set; } = null!;

    [Required]
    [Display(Name = "Цена")]
    [Range(0, 1_000_000)]
    public int Price { get; set; }

    [Required]
    [Display(Name = "Производитель")]
    public string Manufacturer { get; set; } = null!;

    [Required]
    [Display(Name = "Картинка товара")]
    public string? ImagePath { get; set; } = null!;

    [Display(Name = "Картинка товара")]
    public IFormFile? NewImage { get; set; }

    public bool RemoveImage { get; set; }
}