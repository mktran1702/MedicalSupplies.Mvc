using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MedicalSupplies.Mvc.Models;

namespace MedicalSupplies.Mvc.Data;

public class MedicalSupplyDbContext
    : IdentityDbContext<ApplicationUser>
{
    public MedicalSupplyDbContext(
        DbContextOptions<MedicalSupplyDbContext> options)
        : base(options)
    {
    }

    public DbSet<Supply> Supplies => Set<Supply>();

    public DbSet<SupplyCategory> SupplyCategories => Set<SupplyCategory>();

    public DbSet<Issue> Issues => Set<Issue>();

    public DbSet<IssueItem> IssueItems => Set<IssueItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Supply>()
            .HasIndex(x => x.SupplyCode)
            .IsUnique();

        modelBuilder.Entity<Supply>()
            .Property(x => x.RowVersion)
            .IsRowVersion();

        modelBuilder.Entity<Supply>()
            .HasQueryFilter(x => !x.IsDeleted);

        // =========================
        // Decimal Precision
        // =========================

        modelBuilder.Entity<Supply>()
            .Property(x => x.UnitPrice)
            .HasColumnType("decimal(18,2)");

        modelBuilder.Entity<Issue>()
            .Property(x => x.TotalAmount)
            .HasColumnType("decimal(18,2)");

        modelBuilder.Entity<IssueItem>()
            .Property(x => x.UnitPrice)
            .HasColumnType("decimal(18,2)");

        // =========================
        // Seed Categories
        // =========================

        modelBuilder.Entity<SupplyCategory>().HasData(

            new SupplyCategory
            {
                Id = 1,
                Name = "Protective Equipment"
            },

            new SupplyCategory
            {
                Id = 2,
                Name = "Medical Tools"
            },

            new SupplyCategory
            {
                Id = 3,
                Name = "Chemicals"
            }
        );

        // =========================
        // Seed Supplies
        // =========================

        modelBuilder.Entity<Supply>().HasData(

            new Supply
            {
                Id = 1,
                SupplyCode = "MS001",
                Name = "N95 Mask",
                Supplier = "3M",
                UnitPrice = 25000,
                Quantity = 0,
                MinStock = 20,
                LastUpdatedAt = new DateTime(2026, 1, 1),
                SupplyCategoryId = 1,

                CreatedAt = new DateTime(2026, 1, 1),
                IsDeleted = false,
                DeletedAt = null
            },

            new Supply
            {
                Id = 2,
                SupplyCode = "MS002",
                Name = "Latex Gloves",
                Supplier = "Tanaphar",
                UnitPrice = 50000,
                Quantity = 150,
                MinStock = 50,
                LastUpdatedAt = new DateTime(2026, 1, 1),
                SupplyCategoryId = 1,

                CreatedAt = new DateTime(2026, 1, 1),
                IsDeleted = false,
                DeletedAt = null
            },

            new Supply
            {
                Id = 3,
                SupplyCode = "MS003",
                Name = "Face Shield",
                Supplier = "3M",
                UnitPrice = 75000,
                Quantity = 10,
                MinStock = 20,
                LastUpdatedAt = new DateTime(2026, 1, 1),
                SupplyCategoryId = 1,

                CreatedAt = new DateTime(2026, 1, 1),
                IsDeleted = false,
                DeletedAt = null
            },

            new Supply
            {
                Id = 4,
                SupplyCode = "MS004",
                Name = "Syringe 5ml",
                Supplier = "Vinahoc",
                UnitPrice = 1500,
                Quantity = 500,
                MinStock = 100,
                LastUpdatedAt = new DateTime(2026, 1, 1),
                SupplyCategoryId = 2,

                CreatedAt = new DateTime(2026, 1, 1),
                IsDeleted = false,
                DeletedAt = null
            },

            new Supply
            {
                Id = 5,
                SupplyCode = "MS005",
                Name = "Thermometer",
                Supplier = "Omron",
                UnitPrice = 120000,
                Quantity = 35,
                MinStock = 10,
                LastUpdatedAt = new DateTime(2026, 1, 1),
                SupplyCategoryId = 2,

                CreatedAt = new DateTime(2026, 1, 1),
                IsDeleted = false,
                DeletedAt = null
            },

            new Supply
            {
                Id = 6,
                SupplyCode = "MS006",
                Name = "Stethoscope",
                Supplier = "3M",
                UnitPrice = 350000,
                Quantity = 20,
                MinStock = 5,
                LastUpdatedAt = new DateTime(2026, 1, 1),
                SupplyCategoryId = 2,

                CreatedAt = new DateTime(2026, 1, 1),
                IsDeleted = false,
                DeletedAt = null
            },

            new Supply
            {
                Id = 7,
                SupplyCode = "MS007",
                Name = "Alcohol 70%",
                Supplier = "Pharmacity",
                UnitPrice = 15000,
                Quantity = 80,
                MinStock = 20,
                LastUpdatedAt = new DateTime(2026, 1, 1),
                SupplyCategoryId = 3,

                CreatedAt = new DateTime(2026, 1, 1),
                IsDeleted = false,
                DeletedAt = null
            },

            new Supply
            {
                Id = 8,
                SupplyCode = "MS008",
                Name = "Hydrogen Peroxide",
                Supplier = "DHG Pharma",
                UnitPrice = 22000,
                Quantity = 60,
                MinStock = 20,
                LastUpdatedAt = new DateTime(2026, 1, 1),
                SupplyCategoryId = 3,

                CreatedAt = new DateTime(2026, 1, 1),
                IsDeleted = false,
                DeletedAt = null
            },

            new Supply
            {
                Id = 9,
                SupplyCode = "MS009",
                Name = "Betadine",
                Supplier = "Mundipharma",
                UnitPrice = 45000,
                Quantity = 50,
                MinStock = 15,
                LastUpdatedAt = new DateTime(2026, 1, 1),
                SupplyCategoryId = 3,

                CreatedAt = new DateTime(2026, 1, 1),
                IsDeleted = false,
                DeletedAt = null
            },

            new Supply
            {
                Id = 10,
                SupplyCode = "MS010",
                Name = "Disinfectant Spray",
                Supplier = "Lix",
                UnitPrice = 55000,
                Quantity = 30,
                MinStock = 10,
                LastUpdatedAt = new DateTime(2026, 1, 1),
                SupplyCategoryId = 3,

                CreatedAt = new DateTime(2026, 1, 1),
                IsDeleted = false,
                DeletedAt = null
            }
        );
    }
}