using MedicalSupplies.Mvc.Models;
using MedicalSupplies.Mvc.ViewModels;

namespace MedicalSupplies.Mvc.Services;

public interface ISupplyService
{
    // ============================
    // Lab03
    // ============================

    IEnumerable<Supply> GetAll();

    Supply? GetById(int id);

    SupplyStatsViewModel GetStats();

    IEnumerable<Supply> Search(
        string? keyword,
        decimal? minPrice,
        string? sort);

    Supply Create(
        SupplyCreateViewModel model);

    // ============================
    // Lab04
    // ============================

    Task<List<SupplyListItemViewModel>>
        GetAllAsync();

    Task<List<SupplyListItemViewModel>>
        FilterAsync(
            int? categoryId,
            decimal? minPrice,
            decimal? maxPrice);

    Task<List<SupplyListItemViewModel>> GetLowStockAsync();

    Task<SupplyDetailViewModel?>
        GetByIdAsync(int id);

    // ============================
    // Lab05
    // ============================

    Task<SupplyEditViewModel?> GetEditModelAsync(int id);

    Task<bool> UpdateAsync(SupplyEditViewModel model);

    Task<SupplyDeleteViewModel?> GetDeleteModelAsync(int id);

    Task<bool> SoftDeleteAsync(int id, byte[] rowVersion);

    Task<List<SupplyTrashViewModel>> GetTrashAsync();

    Task<bool> RestoreAsync(int id);

    Task<bool> AdjustQuantityAsync(SupplyAdjustQuantityViewModel model);

    Task<SupplyImageViewModel?> GetImageModelAsync(int id);

    Task<bool> ReplaceImageAsync(int id, IFormFile file);
}