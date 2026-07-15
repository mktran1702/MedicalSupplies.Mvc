using System.ComponentModel.DataAnnotations;

namespace MedicalSupplies.Mvc.ViewModels;

public class SupplyImageViewModel
{
    public int Id { get; set; }

    public string Name { get; set; } = "";

    public string? CurrentImage { get; set; }

    [Display(Name = "Ảnh mới")]
    public IFormFile? ImageFile { get; set; }
}