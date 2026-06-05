using Microsoft.AspNetCore.Mvc;
using MedicalSupplies.Mvc.Models;
using MedicalSupplies.Mvc.Services;
using MedicalSupplies.Mvc.ViewModels;

namespace MedicalSupplies.Mvc.Controllers;

public class SuppliesController : Controller
{
    private readonly SupplyService _service;

    public SuppliesController(SupplyService service)
    {
        _service = service;
    }

    // GET /Supplies?searchTerm=...&category=...
    public IActionResult Index(string searchTerm, string category)
    {
        var query = _service.GetAll();

        // Tìm kiếm theo tên hoặc mã SKU
        if (!string.IsNullOrEmpty(searchTerm))
        {
            query = query.Where(s => s.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) 
                                || s.Sku.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));
        }

        // Lọc theo nhóm vật tư
        if (!string.IsNullOrEmpty(category))
        {
            query = query.Where(s => s.Category == category);
        }

        var viewModels = query.Select(s => new SupplyListItemViewModel
        {
            Id = s.Id, Sku = s.Sku, Name = s.Name, Category = s.Category,
            UnitPrice = s.UnitPrice, Quantity = s.Quantity, MinStock = s.MinStock
        }).ToList();

        // Truyền dữ liệu tìm kiếm ngược lại View để giữ bộ lọc trên UI
        ViewData["CurrentSearch"] = searchTerm;
        ViewData["CurrentCategory"] = category;
    
        // Lấy danh sách nhóm duy nhất để làm dropdown chọn lọc
        ViewData["Categories"] = _service.GetAll().Select(s => s.Category).Distinct().ToList();

        return View(viewModels);
    }

    // 2. GET: /Supplies/Detail/1
    public IActionResult Detail(int id)
    {
        var supply = _service.GetById(id);
        if (supply == null) return NotFound("Vật tư không tồn tại trong hệ thống."); // Trả về 404
        
        return View(MapToDetail(supply));
    }

    // 3. GET: /Supplies/Stats
    public IActionResult Stats()
    {
        return View(_service.GetStats());
    }

    // 4. Action trả về Content (Text)
    public IActionResult SupplyText()
    {
        return Content("Hệ thống quản lý vật tư y tế Mini Medical Supplies Catalog MVC.");
    }

    // 5. Action trả về JSON
    public IActionResult SupplyJson()
    {
        return Json(_service.GetAll());
    }

    // 6. Action chuyển hướng
    public IActionResult GoToList()
    {
        return RedirectToAction(nameof(Index));
    }

    // 7. Action test lỗi 404
    public IActionResult Force404()
    {
        return NotFound("Đây là trang 404 demo.");
    }

    [HttpGet]
    public IActionResult Search(
        string? keyword,
        decimal? minPrice,
        string? sort)
    {
        var supplies = _service
            .Search(keyword, minPrice, sort)
            .Select(MapToListItem)
            .ToList();

        var vm = new SupplySearchViewModel
        {
            Keyword = keyword ?? "",
            MinPrice = minPrice,
            Sort = sort ?? "",
            Supplies = supplies
        };

        return View(vm);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new SupplyCreateViewModel
        {
            Quantity = 1,
            MinStock = 1
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(
        SupplyCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        _service.Create(model);

        TempData["SuccessMessage"]
            = "Đã thêm vật tư thành công.";

        return RedirectToAction(nameof(Index));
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