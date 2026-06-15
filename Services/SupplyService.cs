using Microsoft.Extensions.Options;
using MedicalSupplies.Mvc.Models;
using MedicalSupplies.Mvc.Options;
using MedicalSupplies.Mvc.Repositories;
using MedicalSupplies.Mvc.ViewModels;

namespace MedicalSupplies.Mvc.Services;

public class SupplyService : ISupplyService
{
    private readonly ISupplyRepository _repository;
    private readonly AppSettings _settings;

    public SupplyService(ISupplyRepository repository, IOptions<AppSettings> options)
    {
        _repository = repository;
        _settings = options.Value;
    }

    public IEnumerable<Supply> GetAll() => _repository.GetAllReadOnlyAsync().Result;

    public Supply? GetById(int id) => _repository.GetByIdAsync(id).Result;

    public SupplyStatsViewModel GetStats()
    {
        var supplies =
            _repository
                .GetAllReadOnlyAsync()
                .Result;

        return new SupplyStatsViewModel
        {
            TotalSupplies =
                supplies.Count,

            TotalQuantity =
                supplies.Sum(x => x.Quantity),

            TotalInventoryValue =
                supplies.Sum(x =>
                    x.UnitPrice * x.Quantity),

            OutOfStockCount =
                supplies.Count(x =>
                    x.Quantity <= 0),

            NeedReorderCount =
                supplies.Count(x =>
                    x.Quantity > 0 &&
                    x.Quantity <= x.MinStock)
        };
    }

    public IEnumerable<Supply> Search(string? keyword, decimal? minPrice, string? sort)
    {
        var supplies = _repository.GetAllReadOnlyAsync().Result.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            supplies = supplies.Where(s =>
                s.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                s.SupplyCode.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                s.Supplier.Contains(keyword, StringComparison.OrdinalIgnoreCase));
        }

        if (minPrice.HasValue) supplies = supplies.Where(s => s.UnitPrice >= minPrice.Value);

        supplies = sort switch
        {
            "price_asc" => supplies.OrderBy(s => s.UnitPrice),
            "price_desc" => supplies.OrderByDescending(s => s.UnitPrice),
            _ => supplies
        };

        return supplies.ToList();
    }

    public Supply Create(SupplyCreateViewModel model)
    {
        var supply = new Supply
        {
            SupplyCode = model.Sku,
            Name = model.Name,
            Supplier = model.Supplier,
            UnitPrice = model.UnitPrice,
            Quantity = model.Quantity,
            MinStock = model.MinStock,
            LastUpdatedAt = DateTime.Now,
            SupplyCategoryId = 1 // Default category
        };

        _repository.AddAsync(supply).Wait();
        _repository.SaveChangesAsync().Wait();
        
        return supply;
    }

    public async Task<List<SupplyListItemViewModel>> GetAllAsync()
    {
        var supplies = await _repository.GetAllReadOnlyAsync();
        return supplies.Select(MapToList).ToList();
    }

    public async Task<SupplyDetailViewModel?> GetByIdAsync(int id)
    {
        var supply = await _repository.GetByIdAsync(id);
        return supply == null ? null : MapToDetail(supply);
    }

    public async Task<List<SupplyListItemViewModel>> FilterAsync(int? categoryId, decimal? minPrice, decimal? maxPrice)
    {
        var supplies = await _repository.FilterAsync(categoryId, minPrice, maxPrice);
        return supplies.Select(MapToList).ToList();
    }

    // --- Private Mappers ---
    private static SupplyListItemViewModel MapToList(Supply s) => new()
    {
        Id = s.Id,
        Name = s.Name,
        Sku = s.SupplyCode,
        Category = s.SupplyCategory?.Name ?? string.Empty,
        UnitPrice = s.UnitPrice,
        Quantity = s.Quantity,
        MinStock = s.MinStock
    };

    private static SupplyDetailViewModel MapToDetail(Supply s) => new()
    {
        Id = s.Id,
        Sku = s.SupplyCode,
        Name = s.Name,
        Category = s.SupplyCategory?.Name ?? string.Empty,
        Supplier = s.Supplier,
        UnitPrice = s.UnitPrice,
        Quantity = s.Quantity,
        MinStock = s.MinStock,
        LastUpdatedAt = s.LastUpdatedAt
    };
}