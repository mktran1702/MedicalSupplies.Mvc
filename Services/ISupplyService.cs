using MedicalSupplies.Mvc.Models;
using MedicalSupplies.Mvc.ViewModels;

namespace MedicalSupplies.Mvc.Services;

public interface ISupplyService
{
    // ===== Lab03 =====

    IEnumerable<Supply> GetAll();

    Supply? GetById(int id);

    SupplyStatsViewModel GetStats();
    
    IEnumerable<Supply> Search(
        string? keyword,
        decimal? minPrice,
        string? sort);

    Supply Create(
        SupplyCreateViewModel model);

    // ===== Lab04 =====

    Task<List<SupplyListItemViewModel>>
        GetAllAsync();

    Task<List<SupplyListItemViewModel>>
        FilterAsync(
            int? categoryId,
            decimal? minPrice,
            decimal? maxPrice);

    Task<SupplyDetailViewModel?>
        GetByIdAsync(int id);
}