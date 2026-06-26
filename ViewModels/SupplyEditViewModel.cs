using System.ComponentModel.DataAnnotations;

namespace MedicalSupplies.Mvc.ViewModels;

public class SupplyEditViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Mã vật tư không được để trống")]
    public string Sku { get; set; } = "";

    [Required(ErrorMessage = "Tên vật tư không được để trống")]
    [StringLength(100,
        ErrorMessage = "Tên vật tư tối đa 100 ký tự")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Nhóm vật tư không được để trống")]
    public string Category { get; set; } = "";

    [Required(ErrorMessage = "Nhà cung cấp không được để trống")]
    public string Supplier { get; set; } = "";

    [Range(1000, 100000000,
        ErrorMessage = "Đơn giá phải từ 1.000 đến 100.000.000")]
    public decimal UnitPrice { get; set; }

    [Range(0, 10000,
        ErrorMessage = "Số lượng tồn phải từ 0 đến 10.000")]
    public int Quantity { get; set; }

    [Range(0, 10000,
        ErrorMessage = "Mức tồn tối thiểu phải từ 0 đến 10.000")]
    public int MinStock { get; set; }

    public byte[] RowVersion { get; set; } = Array.Empty<byte>();
}