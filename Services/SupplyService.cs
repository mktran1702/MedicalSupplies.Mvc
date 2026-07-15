using Microsoft.Extensions.Options;
using MedicalSupplies.Mvc.Models;
using MedicalSupplies.Mvc.Options;
using MedicalSupplies.Mvc.Repositories;
using MedicalSupplies.Mvc.ViewModels;

namespace MedicalSupplies.Mvc.Services;

public class SupplyService : ISupplyService
{
    private readonly ISupplyRepository _repository;
    private readonly IFileUploadService _uploadService;
    private readonly AppSettings _settings;

    public SupplyService(
        ISupplyRepository repository,
        IFileUploadService uploadService,
        IOptions<AppSettings> options)
    {
        _repository = repository;
        _uploadService = uploadService;
        _settings = options.Value;
    }

    // =========================
    // BASIC READ (SYNC WRAPPER)
    // =========================

    public IEnumerable<Supply> GetAll()
        => _repository.GetAllReadOnlyAsync().Result;

    public Supply? GetById(int id)
        => _repository.GetByIdAsync(id).Result;

    // =========================
    // STATS
    // =========================

    public SupplyStatsViewModel GetStats()
    {
        var supplies = _repository.GetAllReadOnlyAsync().Result;

        return new SupplyStatsViewModel
        {
            TotalSupplies = supplies.Count,
            TotalQuantity = supplies.Sum(x => x.Quantity),
            TotalInventoryValue = supplies.Sum(x => x.UnitPrice * x.Quantity),
            OutOfStockCount = supplies.Count(x => x.Quantity <= 0),
            NeedReorderCount = supplies.Count(x =>
                x.Quantity > 0 && x.Quantity <= x.MinStock)
        };
    }

    // =========================
    // SEARCH (Lab03 style)
    // =========================

    public IEnumerable<Supply> Search(string? keyword, decimal? minPrice, string? sort)
    {
        var supplies = _repository.GetAllReadOnlyAsync().Result.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            supplies = supplies.Where(s =>
                s.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                s.Sku.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                s.Supplier.Contains(keyword, StringComparison.OrdinalIgnoreCase));
        }

        if (minPrice.HasValue)
            supplies = supplies.Where(s => s.UnitPrice >= minPrice.Value);

        supplies = sort switch
        {
            "price_asc" => supplies.OrderBy(x => x.UnitPrice),
            "price_desc" => supplies.OrderByDescending(x => x.UnitPrice),
            _ => supplies
        };

        return supplies.ToList();
    }

    // =========================
    // CREATE
    // =========================

    public Supply Create(SupplyCreateViewModel model)
    {
        var entity = new Supply
        {
            SupplyCode = model.Sku,
            Name = model.Name,
            Supplier = model.Supplier,
            UnitPrice = model.UnitPrice,
            Quantity = model.Quantity,
            MinStock = model.MinStock,
            SupplyCategoryId = 1,
            CreatedAt = DateTime.Now,
            LastUpdatedAt = DateTime.Now,
            IsDeleted = false
        };

        _repository.AddAsync(entity).Wait();
        _repository.SaveChangesAsync().Wait();

        return entity;
    }
    // =========================
    // LAB04 LIST / FILTER
    // =========================

    public async Task<List<SupplyListItemViewModel>> GetAllAsync()
    {
        var list = await _repository.GetAllReadOnlyAsync();
        return list.Select(MapToList).ToList();
    }

    public async Task<List<SupplyListItemViewModel>> FilterAsync(
        int? categoryId,
        decimal? minPrice,
        decimal? maxPrice)
    {
        var list = await _repository.FilterAsync(categoryId, minPrice, maxPrice);
        return list.Select(MapToList).ToList();
    }

    public async Task<List<SupplyListItemViewModel>> GetLowStockAsync()
    {
        var list = await _repository.GetLowStockAsync();

        return list
            .Select(MapToList)
            .OrderBy(x => x.Quantity)
            .ToList();
    }

    public async Task<SupplyDetailViewModel?> GetByIdAsync(int id)
    {
        var s = await _repository.GetByIdAsync(id);
        return s == null ? null : MapToDetail(s);
    }

    // =========================
    // EDIT GET MODEL
    // =========================

    public async Task<SupplyEditViewModel?> GetEditModelAsync(int id)
    {
        var s = await _repository.GetByIdAsync(id);
        if (s == null) return null;

        return new SupplyEditViewModel
        {
            Id = s.Id,
            Sku = s.SupplyCode,
            Name = s.Name,
            Category = s.SupplyCategory?.Name ?? "",
            Supplier = s.Supplier,
            UnitPrice = s.UnitPrice,
            Quantity = s.Quantity,
            MinStock = s.MinStock,
            RowVersion = s.RowVersion
        };
    }

    // =========================
    // UPDATE
    // =========================

    public async Task<bool> UpdateAsync(SupplyEditViewModel model)
    {
        var s = await _repository.GetByIdAsync(model.Id);
        if (s == null) return false;

        s.SupplyCode = model.Sku;
        s.Name = model.Name;
        s.Supplier = model.Supplier;
        s.UnitPrice = model.UnitPrice;
        s.Quantity = model.Quantity;
        s.MinStock = model.MinStock;
        s.LastUpdatedAt = DateTime.Now;

        s.RowVersion = model.RowVersion;

        await _repository.UpdateAsync(s);
        await _repository.SaveChangesAsync();

        return true;
    }
    // =========================
    // DELETE MODEL
    // =========================

    public async Task<SupplyDeleteViewModel?> GetDeleteModelAsync(int id)
    {
        var s = await _repository.GetByIdAsync(id);
        if (s == null) return null;

        return new SupplyDeleteViewModel
        {
            Id = s.Id,
            Sku = s.SupplyCode,
            Name = s.Name,
            Category = s.SupplyCategory?.Name ?? "",
            RowVersion = s.RowVersion
        };
    }

    // =========================
    // SOFT DELETE
    // =========================

    public async Task<bool> SoftDeleteAsync(int id, byte[] rowVersion)
    {
        var s = await _repository.GetByIdAsync(id);
        if (s == null) return false;

        s.IsDeleted = true;
        s.DeletedAt = DateTime.Now;
        s.RowVersion = rowVersion;

        await _repository.UpdateAsync(s);
        await _repository.SaveChangesAsync();

        return true;
    }

    // =========================
    // TRASH
    // =========================

    public async Task<List<SupplyTrashViewModel>> GetTrashAsync()
    {
        var list = await _repository.GetDeletedAsync();

        return list.Select(x => new SupplyTrashViewModel
        {
            Id = x.Id,
            Sku = x.SupplyCode,
            Name = x.Name,
            DeletedAt = x.DeletedAt
        }).ToList();
    }

    // =========================
    // RESTORE
    // =========================

    public async Task<bool> RestoreAsync(int id)
    {
        var list = await _repository.GetDeletedAsync();
        var s = list.FirstOrDefault(x => x.Id == id);

        if (s == null) return false;

        s.IsDeleted = false;
        s.DeletedAt = null;

        await _repository.UpdateAsync(s);
        await _repository.SaveChangesAsync();

        return true;
    }

    // =========================
    // ADJUST QUANTITY
    // FIXED (no QuantityChange bug)
    // =========================

    public async Task<bool> AdjustQuantityAsync(SupplyAdjustQuantityViewModel model)
    {
        var s = await _repository.GetByIdAsync(model.Id);
        if (s == null) return false;

        s.Quantity = model.Quantity;
        s.LastUpdatedAt = DateTime.Now;

        await _repository.UpdateAsync(s);
        await _repository.SaveChangesAsync();

        return true;
    }
    // ==========================================
    // IMAGE
    // ==========================================

    public async Task<SupplyImageViewModel?> GetImageModelAsync(int id)
    {
        var supply = await _repository.GetByIdAsync(id);

        if (supply == null)
            return null;

        return new SupplyImageViewModel
        {
            Id = supply.Id,
            Name = supply.Name,
            CurrentImage = supply.ImagePath
        };
    }

    public async Task<bool> ReplaceImageAsync(
        int id,
        IFormFile file)
    {
        var supply = await _repository.GetByIdAsync(id);

        if (supply == null)
            return false;

        var imagePath =
            await _uploadService.UploadSupplyImageAsync(file);

        supply.ImagePath = imagePath;
        supply.LastUpdatedAt = DateTime.Now;

        await _repository.UpdateAsync(supply);
        await _repository.SaveChangesAsync();

        return true;
    }

    // =========================
    // MAPPERS
    // =========================

    private static SupplyListItemViewModel MapToList(Supply s) => new()
    {
        Id = s.Id,
        Sku = s.SupplyCode,
        Name = s.Name,
        Category = s.SupplyCategory?.Name ?? "",
        UnitPrice = s.UnitPrice,
        Quantity = s.Quantity,
        MinStock = s.MinStock
    };

    private static SupplyDetailViewModel MapToDetail(Supply s) => new()
    {
        Id = s.Id,
        Sku = s.SupplyCode,
        Name = s.Name,
        Category = s.SupplyCategory?.Name ?? "",
        Supplier = s.Supplier,
        UnitPrice = s.UnitPrice,
        Quantity = s.Quantity,
        MinStock = s.MinStock,
        LastUpdatedAt = s.LastUpdatedAt,
        ImagePath = s.ImagePath
    };
}