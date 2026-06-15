namespace MedicalSupplies.Mvc.ViewModels;

public class DataHealthViewModel
{
    public bool DatabaseConnected { get; set; }

    public int TotalSupplies { get; set; }

    public int TotalCategories { get; set; }

    public int TotalIssues { get; set; }
}