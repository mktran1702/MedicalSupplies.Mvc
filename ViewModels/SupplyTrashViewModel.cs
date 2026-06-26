namespace MedicalSupplies.Mvc.ViewModels;
public class SupplyTrashViewModel
{
    public int Id { get; set; }

    public string Sku { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public DateTime? DeletedAt { get; set; }
}