namespace MedicalSupplies.Mvc.Models;

public class Issue
{
    public int Id { get; set; }

    public DateTime CreatedAt { get; set; }

    public decimal TotalAmount { get; set; }

    public ICollection<IssueItem> Items { get; set; }
        = new List<IssueItem>();
}