namespace MedicalSupplies.Mvc.ViewModels;

public class AuditLogViewModel
{
    public DateTime Time { get; set; }

    public string Level { get; set; } = "";

    public string Message { get; set; } = "";

    public string? User { get; set; }
}