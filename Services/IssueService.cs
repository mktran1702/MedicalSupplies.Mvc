using Microsoft.EntityFrameworkCore;
using MedicalSupplies.Mvc.Data;
using MedicalSupplies.Mvc.Models;
using MedicalSupplies.Mvc.ViewModels;

namespace MedicalSupplies.Mvc.Services;

public class IssueService : IIssueService
{
    private readonly MedicalSupplyDbContext _context;

    public IssueService(
        MedicalSupplyDbContext context)
    {
        _context = context;
    }

    public async Task<bool>
        CreateIssueAsync(
            IssueCreateViewModel model)
    {
        await using var transaction =
            await _context.Database
                .BeginTransactionAsync();

        try
        {
            var supply =
                await _context.Supplies
                    .FirstOrDefaultAsync(
                        s => s.Id == model.SupplyId);

            if (supply == null)
            {
                throw new Exception(
                    "Không tìm thấy vật tư.");
            }

            if (model.Quantity <= 0)
            {
                throw new Exception(
                    "Số lượng xuất phải lớn hơn 0.");
            }

            if (supply.Quantity < model.Quantity)
            {
                throw new Exception(
                    $"Không đủ số lượng vật tư trong kho! Hiện chỉ còn {supply.Quantity} sản phẩm.");
            }

            var issue = new Issue
            {
                CreatedAt = DateTime.Now,
                TotalAmount =
                    supply.UnitPrice *
                    model.Quantity
            };

            _context.Issues.Add(issue);

            await _context.SaveChangesAsync();

            var item = new IssueItem
            {
                IssueId = issue.Id,
                SupplyId = supply.Id,
                Quantity = model.Quantity,
                UnitPrice = supply.UnitPrice
            };

            _context.IssueItems.Add(item);

            supply.Quantity -= model.Quantity;

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            return true;
        }
        catch
        {
            await transaction.RollbackAsync();

            return false;
        }
    }
}