using MedicalSupplies.Mvc.Models;
using MedicalSupplies.Mvc.ViewModels;

namespace MedicalSupplies.Mvc.Services;

public class SupplyService
{
    private readonly List<Supply> _supplies = new()
    {
        new Supply { Id = 1, Sku = "MED-GLO-01", Name = "Găng tay y tế", Category = "Bảo hộ", Supplier = "Tanaphar", UnitPrice = 50000, Quantity = 150, MinStock = 50, LastUpdatedAt = DateTime.Now },
        new Supply { Id = 2, Sku = "MED-MSK-02", Name = "Khẩu trang N95", Category = "Bảo hộ", Supplier = "3M", UnitPrice = 25000, Quantity = 20, MinStock = 30, LastUpdatedAt = DateTime.Now },
        new Supply { Id = 3, Sku = "MED-SYR-03", Name = "Bơm kim tiêm 5ml", Category = "Dụng cụ", Supplier = "Vinahoc", UnitPrice = 1500, Quantity = 0, MinStock = 100, LastUpdatedAt = DateTime.Now },
        new Supply { Id = 4, Sku = "MED-ALC-04", Name = "Cồn sát trùng 70 độ", Category = "Hóa chất", Supplier = "Pharmacity", UnitPrice = 15000, Quantity = 80, MinStock = 20, LastUpdatedAt = DateTime.Now }
    };

    public IEnumerable<Supply> GetAll() => _supplies;

    public Supply? GetById(int id) => _supplies.FirstOrDefault(s => s.Id == id);

    public SupplyStatsViewModel GetStats()
    {
        return new SupplyStatsViewModel
        {
            TotalSupplies = _supplies.Count,
            TotalQuantity = _supplies.Sum(s => s.Quantity),
            TotalInventoryValue = _supplies.Sum(s => s.UnitPrice * s.Quantity),
            OutOfStockCount = _supplies.Count(s => s.Quantity <= 0),
            NeedReorderCount = _supplies.Count(s => s.Quantity > 0 && s.Quantity <= s.MinStock)
        };
    }
}