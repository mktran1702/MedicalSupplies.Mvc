namespace MedicalSupplies.Mvc.ViewModels;

public class SupplyListItemViewModel
{
    public int Id { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public int MinStock { get; set; }

    // Logic format dữ liệu được xử lý sẵn tại đây
    public string PriceText => $"{UnitPrice:N0} VND";
    public decimal InventoryValue => UnitPrice * Quantity;
    public string InventoryValueText => $"{InventoryValue:N0} VND";

    // Xử lý trạng thái nghiệp vụ 
    public string StockStatus => Quantity switch
    {
        <= 0 => "Hết hàng",
        _ when Quantity <= MinStock => "Cần nhập thêm",
        _ => "Còn hàng"
    };

    public string StockStatusClass => Quantity switch
    {
        <= 0 => "badge bg-danger",
        _ when Quantity <= MinStock => "badge bg-warning text-dark",
        _ => "badge bg-success"
    };
}