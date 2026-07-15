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
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(100)]
    public string Supplier { get; set; } = string.Empty;

    [MaxLength(255)]
    public string? ImagePath { get; set; }

    [Range(0.01, 100000000)]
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

    // ==========================
    // Lab05
    // ==========================
    /// Thời điểm tạo
    public DateTime CreatedAt { get; set; }

    /// Soft Delete
    public bool IsDeleted { get; set; }

    /// Thời điểm xóa mềm
    public DateTime? DeletedAt { get; set; }

    /// Concurrency Token
    /// SQL Server tự quản lý
    [Timestamp]
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();
}