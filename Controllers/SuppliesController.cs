using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MedicalSupplies.Mvc.Models;
using MedicalSupplies.Mvc.Services;
using MedicalSupplies.Mvc.ViewModels;

namespace MedicalSupplies.Mvc.Controllers;

public class SuppliesController : Controller
{
    private readonly ISupplyService _service;
    private readonly ILogger<SuppliesController> _logger;

    public SuppliesController(ISupplyService service, ILogger<SuppliesController> logger)
    {
        _service = service;
        _logger = logger;
    }

    // =====================================================
    // LIST (Lab05)
    // =====================================================
    [HttpGet]
    public async Task<IActionResult> Index(int? categoryId, decimal? minPrice, decimal? maxPrice)
    {
        var supplies = await _service.FilterAsync(categoryId, minPrice, maxPrice);
        return View(supplies);
    }

    // Bổ sung để khớp với route /Supplies/Filter
    [HttpGet]
    public async Task<IActionResult> Filter(int? categoryId, decimal? minPrice, decimal? maxPrice)
    {
        var supplies = await _service.FilterAsync(categoryId, minPrice, maxPrice);
        return View("Index", supplies);
    }

    // =====================================================
    // DETAIL, STATS & LAB04 ENDPOINTS (Giữ nguyên)
    // =====================================================
    [HttpGet]
    public async Task<IActionResult> Detail(int id)
    {
        var model = await _service.GetByIdAsync(id);
        if (model == null) return NotFound("Vật tư không tồn tại.");
        return View(model);
    }

    [HttpGet]
    public IActionResult Stats() => View(_service.GetStats());

    [HttpGet]
    public IActionResult SupplyText() => Content("Mini Medical Supplies System");

    [HttpGet]
    public IActionResult SupplyJson() => Json(_service.GetAll());

    [HttpGet]
    public IActionResult GoToList() => RedirectToAction(nameof(Index));

    [HttpGet]
    public IActionResult Force404() => NotFound("Demo 404");

    [HttpGet]
    public IActionResult Search(string? keyword, decimal? minPrice, string? sort)
    {
        var supplies = _service.Search(keyword, minPrice, sort).Select(MapToListItem).ToList();
        var vm = new SupplySearchViewModel { Keyword = keyword ?? "", MinPrice = minPrice, Sort = sort ?? "", Supplies = supplies };
        return View(vm);
    }

    // =====================================================
    // CREATE
    // =====================================================
    [HttpGet]
    public IActionResult Create() => View(new SupplyCreateViewModel { Quantity = 1, MinStock = 1 });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(SupplyCreateViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        _service.Create(model);
        _logger.LogInformation("Supply created: {Name}", model.Name);
        TempData["SuccessMessage"] = "Đã thêm vật tư thành công.";
        return RedirectToAction(nameof(Index));
    }

    // =====================================================
    // EDIT (Xử lý Concurrency)
    // =====================================================
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _service.GetEditModelAsync(id);
        return model == null ? NotFound() : View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(SupplyEditViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        try
        {
            await _service.UpdateAsync(model);
            TempData["SuccessMessage"] = "Cập nhật thành công.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateConcurrencyException ex)
        {
            _logger.LogWarning(ex, "Concurrency error on Edit ID {Id}", model.Id);
            ModelState.AddModelError("", "Dữ liệu đã bị thay đổi bởi người khác.");
            return View(model);
        }
    }

    // =====================================================
    // DELETE (Soft Delete)
    // =====================================================
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var model = await _service.GetDeleteModelAsync(id);
        return model == null ? NotFound() : View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, string rowVersion) // Nhận là string
    {
        try
        {
            // Chuyển từ string Base64 về mảng byte
            byte[] rv = Convert.FromBase64String(rowVersion);
            
            var success = await _service.SoftDeleteAsync(id, rv);
            
            if (success)
            {
                TempData["SuccessMessage"] = "Đã chuyển vật tư vào thùng rác.";
                return RedirectToAction(nameof(Trash)); // Điều hướng về Trash
            }
            return NotFound();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Lỗi khi xóa vật tư ID={Id}", id);
            TempData["ErrorMessage"] = "Có lỗi xảy ra khi xóa dữ liệu.";
            return RedirectToAction(nameof(Delete), new { id });
        }
    }
    // =====================================================
    // TRASH & RESTORE
    // =====================================================
    [HttpGet]
    public async Task<IActionResult> Trash() => View(await _service.GetTrashAsync());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Restore(int id)
    {
        await _service.RestoreAsync(id);
        return RedirectToAction(nameof(Trash));
    }

    // =====================================================
    // ADJUST QUANTITY
    // =====================================================
    [HttpGet]
    public async Task<IActionResult> AdjustStock(int id)
    {
        var model = await _service.GetByIdAsync(id);
        return model == null ? NotFound() : View(new SupplyAdjustQuantityViewModel { Id = model.Id, Name = model.Name });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AdjustQuantity(SupplyAdjustQuantityViewModel model)
    {
        await _service.AdjustQuantityAsync(model);
        return RedirectToAction(nameof(Index));
    }

    // =====================================================
    // MAPPERS
    // =====================================================
    private static SupplyListItemViewModel MapToListItem(Supply s) => new()
    {
        Id = s.Id, Sku = s.Sku, Name = s.Name, Category = s.Category,
        UnitPrice = s.UnitPrice, Quantity = s.Quantity, MinStock = s.MinStock
    };
}