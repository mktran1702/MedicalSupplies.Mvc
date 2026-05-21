namespace MedicalSupplies.Mvc.ViewModels;

public class SupplyDetailViewModel : SupplyListItemViewModel
{
    public string Supplier { get; set; } = string.Empty;
    public DateTime LastUpdatedAt { get; set; }
    public string LastUpdatedText => LastUpdatedAt.ToString("dd/MM/yyyy HH:mm");

    public string ReorderSuggestion => Quantity switch
    {
        <= 0 => "Cảnh báo đỏ: Vật tư đã cạn kiệt, cần nhập khẩn cấp!",
        _ when Quantity <= MinStock => $"Cần nhập thêm. Tồn kho đang ở mức {Quantity}, dưới mức an toàn ({MinStock}).",
        _ => "Tồn kho an toàn, chưa cần nhập thêm."
    };
}