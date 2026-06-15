namespace MedicalSupplies.Mvc.ViewModels;

public class SupplyListItemViewModel
{
    public int Id { get; set; }

    public string Sku { get; set; } = "";

    public string Name { get; set; } = "";

    public string Category { get; set; } = "";

    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; }

    public int MinStock { get; set; }

    // =====================
    // FORMAT HIỂN THỊ GIÁ
    // =====================

    public string PriceText =>
        UnitPrice.ToString("N0") + " VNĐ";

    // =====================
    // TRẠNG THÁI TỒN KHO
    // =====================

    public string StockStatus
    {
        get
        {
            if (Quantity <= 0)
                return "Hết hàng";

            if (Quantity <= MinStock)
                return "Cần nhập hàng";

            return "Còn hàng";
        }
    }

    public string StockStatusClass
    {
        get
        {
            if (Quantity <= 0)
                return "badge-danger";

            if (Quantity <= MinStock)
                return "badge-warning";

            return "badge-success";
        }
    }
}