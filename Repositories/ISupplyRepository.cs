using MedicalSupplies.Mvc.Models;

namespace MedicalSupplies.Mvc.Repositories;

public interface ISupplyRepository
{
    Task<List<Supply>> GetAllAsync();

    Task<List<Supply>> GetAllReadOnlyAsync();

    Task<List<Supply>> FilterAsync(
        int? categoryId,
        decimal? minPrice,
        decimal? maxPrice);

    Task<Supply?> GetByIdAsync(int id);

    Task AddAsync(Supply supply);

    Task SaveChangesAsync();

    Task UpdateAsync(Supply supply);

    Task DeleteAsync(Supply supply);

    Task<List<Supply>> GetDeletedAsync();

    Task<List<Supply>> GetLowStockAsync();
}