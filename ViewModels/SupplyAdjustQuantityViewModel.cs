using System.ComponentModel.DataAnnotations;

namespace MedicalSupplies.Mvc.ViewModels;

public class SupplyAdjustQuantityViewModel
{
    public int Id { get; set; }

    public string Sku { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    [Required]
    [Range(0, 100000)]
    public int Quantity { get; set; }

    public byte[] RowVersion { get; set; } = Array.Empty<byte>();
}