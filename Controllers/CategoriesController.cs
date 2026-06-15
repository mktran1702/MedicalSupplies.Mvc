using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MedicalSupplies.Mvc.Data;

namespace MedicalSupplies.Mvc.Controllers;

public class CategoriesController : Controller
{
    private readonly MedicalSupplyDbContext _context;

    public CategoriesController(
        MedicalSupplyDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var categories = await _context
            .SupplyCategories
            .Include(c => c.Supplies)
            .AsNoTracking()
            .ToListAsync();

        return View(categories);
    }
}