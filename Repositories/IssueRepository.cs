using MedicalSupplies.Mvc.Data;
using MedicalSupplies.Mvc.Models;

namespace MedicalSupplies.Mvc.Repositories;

public class IssueRepository : IIssueRepository
{
    private readonly MedicalSupplyDbContext _context;

    public IssueRepository(
        MedicalSupplyDbContext context)
    {
        _context = context;
    }

    public async Task AddIssueAsync(Issue issue)
    {
        await _context.Issues.AddAsync(issue);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}