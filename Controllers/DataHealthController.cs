using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MedicalSupplies.Mvc.Data;
using MedicalSupplies.Mvc.ViewModels;

namespace MedicalSupplies.Mvc.Controllers;

[Authorize(Policy = "CanViewAuditLog")]
public class DataHealthController : Controller
{
    private readonly MedicalSupplyDbContext _context;

    public DataHealthController(MedicalSupplyDbContext context)
    {
        _context = context;
    }

    // =====================================================
    // DATA HEALTH
    // =====================================================

    [HttpGet]
    public IActionResult Index()
    {
        var vm = new DataHealthViewModel
        {
            DatabaseConnected = _context.Database.CanConnect(),

            TotalSupplies = _context.Supplies.Count(),

            TotalCategories = _context.SupplyCategories.Count(),

            TotalIssues = _context.Issues.Count()
        };

        return View(vm);
    }
}