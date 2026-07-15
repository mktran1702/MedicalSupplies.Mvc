namespace MedicalSupplies.Mvc.ViewModels;

public class SupplyDetailViewModel
{
    public int Id { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Supplier { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public int MinStock { get; set; }
    public DateTime LastUpdatedAt { get; set; }

    public string InventoryValueText => $"{(UnitPrice * Quantity):N0} VNĐ";
    public string LastUpdatedText => LastUpdatedAt.ToString("dd/MM/yyyy HH:mm");
    public string PriceText => $"{UnitPrice:N0} VNĐ";

    public string StockStatus => Quantity switch
    {
        <= 0 => "Out Of Stock",
        var q when q <= MinStock => "Need Reorder",
        _ => "Healthy Stock"
    };

    public string StockStatusClass => Quantity switch
    {
        <= 0 => "badge bg-danger",
        var q when q <= MinStock => "badge bg-warning",
        _ => "badge bg-success"
    };

    public string ReorderSuggestion => Quantity <= MinStock 
        ? $"Nên nhập thêm ít nhất {MinStock * 2 - Quantity}" 
        : "Không cần nhập thêm";

    public DateTime CreatedAt { get; set; }

    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    public string? ImagePath { get; set; }
}
