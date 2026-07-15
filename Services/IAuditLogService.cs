using MedicalSupplies.Mvc.ViewModels;

namespace MedicalSupplies.Mvc.Services;

public interface IAuditLogService
{
    Task<SecurityDashboardViewModel> GetDashboardAsync();
}