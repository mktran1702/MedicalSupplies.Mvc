using Microsoft.AspNetCore.Mvc;
using MedicalSupplies.Mvc.Models;
using MedicalSupplies.Mvc.Services;
using MedicalSupplies.Mvc.ViewModels;

namespace MedicalSupplies.Mvc.Controllers;

public class SuppliesController : Controller
{
    private readonly ISupplyService _service;

    public SuppliesController(ISupplyService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult Index(string? searchTerm, string? category)
    {
        var query = _service.GetAll().AsQueryable();

        if (!string.IsNullOrEmpty(searchTerm))
        {
            query = query.Where(s => s.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) 
                                  || s.Sku.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrEmpty(category))
        {
            query = query.Where(s => s.Category == category);
        }

        var viewModels = query.Select(s => new SupplyListItemViewModel
        {
            Id = s.Id, 
            Sku = s.Sku, 
            Name = s.Name, 
            Category = s.Category,
            UnitPrice = s.UnitPrice, 
            Quantity = s.Quantity, 
            MinStock = s.MinStock
        }).ToList();

        ViewData["CurrentSearch"] = searchTerm;
        ViewData["CurrentCategory"] = category;
        ViewData["Categories"] = _service.GetAll().Select(s => s.Category).Distinct().ToList();

        return View(viewModels);
    }

    [HttpGet]
    public IActionResult Detail(int id)
    {
        var supply = _service.GetById(id);
        if (supply == null) return NotFound("Vật tư không tồn tại trong hệ thống.");
        
        return View(MapToDetail(supply));
    }

    [HttpGet]
    public IActionResult Stats()
    {
        return View(_service.GetStats());
    }

    [HttpGet]
    public IActionResult SupplyText() => Content("Hệ thống quản lý vật tư y tế Mini Medical Supplies Catalog MVC.");

    [HttpGet]
    public IActionResult SupplyJson() => Json(_service.GetAll());

    [HttpGet]
    public IActionResult GoToList() => RedirectToAction(nameof(Index));

    [HttpGet]
    public IActionResult Force404() => NotFound("Đây là trang 404 demo.");

    [HttpGet]
    public IActionResult Search(string? keyword, decimal? minPrice, string? sort)
    {
        var supplies = _service.Search(keyword, minPrice, sort)
                               .Select(MapToListItem)
                               .ToList();

        var vm = new SupplySearchViewModel
        {
            Keyword = keyword ?? string.Empty,
            MinPrice = minPrice,
            Sort = sort ?? string.Empty,
            Supplies = supplies
        };

        return View(vm);
    }

    [HttpGet]
    public IActionResult Create() => View(new SupplyCreateViewModel { Quantity = 1, MinStock = 1 });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(SupplyCreateViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        _service.Create(model);
        TempData["SuccessMessage"] = "Đã thêm vật tư thành công.";
        
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Filter(int? categoryId, decimal? minPrice, decimal? maxPrice)
    {
        var supplies = await _service.FilterAsync(categoryId, minPrice, maxPrice);
        var vm = new SupplyFilterViewModel
        {
            CategoryId = categoryId,
            MinPrice = minPrice,
            MaxPrice = maxPrice,
            Supplies = supplies
        };

        return View(vm);
    }

    // --- Private Mappers ---
    private static SupplyListItemViewModel MapToListItem(Supply s) => new()
    {
        Id = s.Id, Sku = s.Sku, Name = s.Name, Category = s.Category,
        UnitPrice = s.UnitPrice, Quantity = s.Quantity, MinStock = s.MinStock
    };

    private static SupplyDetailViewModel MapToDetail(Supply s) => new()
    {
        Id = s.Id, Sku = s.Sku, Name = s.Name, Category = s.Category, Supplier = s.Supplier,
        UnitPrice = s.UnitPrice, Quantity = s.Quantity, MinStock = s.MinStock, LastUpdatedAt = s.LastUpdatedAt
    };
}