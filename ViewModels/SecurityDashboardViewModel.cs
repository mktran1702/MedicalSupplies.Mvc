namespace MedicalSupplies.Mvc.ViewModels;

public class SecurityDashboardViewModel
{
    public int TotalLogs { get; set; }

    public int TotalWarnings { get; set; }

    public int TotalErrors { get; set; }

    public List<AuditLogViewModel> Logs { get; set; }
        = new();
}