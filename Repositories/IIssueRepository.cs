using MedicalSupplies.Mvc.Models;

namespace MedicalSupplies.Mvc.Repositories;

public interface IIssueRepository
{
    Task AddIssueAsync(Issue issue);

    Task SaveChangesAsync();
}