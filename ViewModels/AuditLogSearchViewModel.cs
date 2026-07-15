namespace MedicalSupplies.Mvc.ViewModels;

public class AuditLogSearchViewModel
{
    public string? Keyword { get; set; }

    public List<AuditLogViewModel> Logs { get; set; }
        = new();
}