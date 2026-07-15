using Microsoft.EntityFrameworkCore;
using MedicalSupplies.Mvc.Data;
using MedicalSupplies.Mvc.Models;

namespace MedicalSupplies.Mvc.Repositories;

public class SupplyRepository : ISupplyRepository
{
    private readonly MedicalSupplyDbContext _context;

    public SupplyRepository(
        MedicalSupplyDbContext context)
    {
        _context = context;
    }

    public async Task<List<Supply>>
        FilterAsync(
            int? categoryId,
            decimal? minPrice,
            decimal? maxPrice)
    {
        var query =
            _context.Supplies
                .Include(s => s.SupplyCategory)
                .AsNoTracking()
                .AsQueryable();

        if (categoryId.HasValue)
        {
            query = query.Where(
                s => s.SupplyCategoryId
                    == categoryId);
        }

        if (minPrice.HasValue)
        {
            query = query.Where(
                s => s.UnitPrice
                    >= minPrice);
        }

        if (maxPrice.HasValue)
        {
            query = query.Where(
                s => s.UnitPrice
                    <= maxPrice);
        }

        return await query.ToListAsync();
    }

    public async Task<List<Supply>> GetAllAsync()
    {
        return await _context.Supplies
            .Include(s => s.SupplyCategory)
            .ToListAsync();
    }

    public async Task<List<Supply>> GetAllReadOnlyAsync()
    {
        return await _context.Supplies
            .Include(s => s.SupplyCategory)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Supply?> GetByIdAsync(int id)
    {
        return await _context.Supplies
            .Include(s => s.SupplyCategory)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task AddAsync(Supply supply)
    {
        await _context.Supplies.AddAsync(supply);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    public Task UpdateAsync(Supply supply)
    {
        _context.Supplies.Update(supply);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Supply supply)
    {
        _context.Supplies.Update(supply);
        return Task.CompletedTask;
    }

    public async Task<List<Supply>> GetDeletedAsync()
    {
        return await _context.Supplies
            .IgnoreQueryFilters()
            .Include(x => x.SupplyCategory)
            .Where(x => x.IsDeleted)
            .ToListAsync();
    }

    public async Task<List<Supply>> GetLowStockAsync()
    {
        return await _context.Supplies
            .Include(x => x.SupplyCategory)
            .Where(x =>
                !x.IsDeleted &&
                x.Quantity <= x.MinStock)
            .OrderBy(x => x.Quantity)
            .ThenBy(x => x.Name)
            .AsNoTracking()
            .ToListAsync();
    }
}

