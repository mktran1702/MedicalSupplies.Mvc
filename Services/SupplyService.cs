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
    public IEnumerable<Supply> Search(
    string? keyword,
    decimal? minPrice,
    string? sort)
    {
        var query = _supplies.AsEnumerable();


        if (!string.IsNullOrWhiteSpace(keyword))
        {
            query = query.Where(s =>
                s.Name.Contains(
                    keyword,
                    StringComparison.OrdinalIgnoreCase)

                ||

                s.Sku.Contains(
                    keyword,
                    StringComparison.OrdinalIgnoreCase)

                ||

                s.Category.Contains(
                    keyword,
                    StringComparison.OrdinalIgnoreCase)

                ||

                s.Supplier.Contains(
                    keyword,
                    StringComparison.OrdinalIgnoreCase));
        }

        if (minPrice.HasValue)
        {
            query = query.Where(
                s => s.UnitPrice >= minPrice.Value);
        }

        if(sort == "price_asc")
        {
            query = query.OrderBy(
                s => s.UnitPrice);
        }
        else if(sort == "price_desc")
        {
            query = query.OrderByDescending(
                s => s.UnitPrice);
        }

        return query.ToList();

    }
    public Supply Create(
    SupplyCreateViewModel model)
    {
        var newId = _supplies.Max(s => s.Id) + 1;

        var supply = new Supply
        {
            Id = newId,
            Sku = model.Sku,
            Name = model.Name,
            Category = model.Category,
            Supplier = model.Supplier,
            UnitPrice = model.UnitPrice,
            Quantity = model.Quantity,
            MinStock = model.MinStock,
            LastUpdatedAt = DateTime.Now
        };

        _supplies.Add(supply);

        return supply;
    }
}
