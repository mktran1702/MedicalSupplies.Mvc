using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MedicalSupplies.Mvc.Models;

public class Supply
{
    public int Id { get; set; }

    [Required]
    [StringLength(30)]
    public string SupplyCode { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Supplier { get; set; } = string.Empty;

    [Range(0, 100000000)]
    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }

    [Range(0, 100000)]
    public int Quantity { get; set; }

    [Range(0, 100000)]
    public int MinStock { get; set; }

    public DateTime LastUpdatedAt { get; set; }

    public int SupplyCategoryId { get; set; }
    public SupplyCategory? SupplyCategory { get; set; }

    [NotMapped]
    public string Sku
    {
        get => SupplyCode;
        set => SupplyCode = value;
    }

    [NotMapped]
    public string Category => SupplyCategory?.Name ?? string.Empty;

    public ICollection<IssueItem> IssueItems { get; set; } = new List<IssueItem>();
}