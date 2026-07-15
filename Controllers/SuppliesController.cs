using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MedicalSupplies.Mvc.Models;
using MedicalSupplies.Mvc.Services;
using MedicalSupplies.Mvc.ViewModels;
using Microsoft.AspNetCore.Authorization;

namespace MedicalSupplies.Mvc.Controllers;

public class SuppliesController : Controller
{
    private readonly ISupplyService _service;
    private readonly ILogger<SuppliesController> _logger;

    public SuppliesController(
        ISupplyService service,
        ILogger<SuppliesController> logger)
    {
        _service = service;
        _logger = logger;
    }

    // =====================================================
    // LIST (Lab05)
    // =====================================================
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Index(int? categoryId, decimal? minPrice, decimal? maxPrice)
    {
        _logger.LogInformation(
        "Supply list viewed by {User}",
        User.Identity?.Name ?? "Anonymous");
        var supplies = await _service.FilterAsync(categoryId, minPrice, maxPrice);
        return View(supplies);
    }

    // Bổ sung để khớp với route /Supplies/Filter
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Filter(int? categoryId, decimal? minPrice, decimal? maxPrice)
    {
        var supplies = await _service.FilterAsync(categoryId, minPrice, maxPrice);
        return View("Index", supplies);
    }

    // =====================================================
    // LOW STOCK DASHBOARD
    // =====================================================
    [HttpGet]
    [Authorize(Policy = "CanIssueSupply")]
    public async Task<IActionResult> LowStock()
    {
        var supplies = await _service.GetLowStockAsync();

        _logger.LogInformation(
            "Low Stock Dashboard viewed by {User}. Total={Count}",
            User.Identity?.Name,
            supplies.Count);

        return View(supplies);
    }

    // =====================================================
    // DETAIL, STATS & LAB04 ENDPOINTS (Giữ nguyên)
    // =====================================================
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Detail(int id)
    {
        var model =
            await _service.GetByIdAsync(id);

        if (model == null)
            return NotFound();

        _logger.LogInformation(
            "Supply {SupplyId} viewed by {User}.",
            id,
            User.Identity?.Name ?? "Anonymous");

        return View(model);
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Stats() => View(_service.GetStats());

    [HttpGet]
    [AllowAnonymous]
    public IActionResult SupplyText() => Content("Mini Medical Supplies System");

    [HttpGet]
    [AllowAnonymous]
    public IActionResult SupplyJson() => Json(_service.GetAll());

    [HttpGet]
    [AllowAnonymous]
    public IActionResult GoToList() => RedirectToAction(nameof(Index));

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Force404() => NotFound("Demo 404");

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Search(
        string? keyword,
        decimal? minPrice,
        string? sort)
    {
        _logger.LogInformation(
            "Supply search by {User}. Keyword={Keyword}",
            User.Identity?.Name ?? "Anonymous",
            keyword);

        var supplies =
            _service.Search(keyword, minPrice, sort)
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

    // =====================================================
    // CREATE
    // =====================================================
    [HttpGet]
    [Authorize(Policy = "CanIssueSupply")]
    public IActionResult Create() => View(new SupplyCreateViewModel { Quantity = 1, MinStock = 1 });

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "CanIssueSupply")]
    public IActionResult Create(SupplyCreateViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        _service.Create(model);

        _logger.LogInformation(
            "User {User} created supply {SupplyCode} - {Name}",
            User.Identity?.Name,
            model.Sku,
            model.Name);

        TempData["SuccessMessage"] = "Đã thêm vật tư thành công.";
        return RedirectToAction(nameof(Index));
    }

    // =====================================================
    // EDIT
    // =====================================================
    [HttpGet]
    [Authorize(Policy = "CanIssueSupply")]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _service.GetEditModelAsync(id);
        return model == null ? NotFound() : View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "CanIssueSupply")]
    public async Task<IActionResult> Edit(SupplyEditViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        try
        {
            await _service.UpdateAsync(model);

            _logger.LogInformation(
                "User {User} updated supply ID={Id}",
                User.Identity?.Name,
                model.Id);

            TempData["SuccessMessage"] = "Cập nhật thành công.";

            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateConcurrencyException ex)
        {
            _logger.LogWarning(
                ex,
                "Concurrency conflict. User={User}, Supply={Id}",
                User.Identity?.Name,
                model.Id);

            ModelState.AddModelError(
                "",
                "Dữ liệu đã được người khác cập nhật.");

            return View(model);
        }
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ReplaceImage(int id)
    {
        var model = await _service.GetImageModelAsync(id);

        if (model == null)
            return NotFound();

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ReplaceImage(
        SupplyImageViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        if (model.ImageFile == null || model.ImageFile.Length == 0)
        {
            ModelState.AddModelError("", "Vui lòng chọn ảnh.");

            var vm = await _service.GetImageModelAsync(model.Id);

            return View(vm);
        }

        try
        {
            var success = await _service.ReplaceImageAsync(
                model.Id,
                model.ImageFile);

            if (!success)
                return NotFound();

            _logger.LogInformation(
                "Supply {SupplyId} image replaced by {User}.",
                model.Id,
                User.Identity?.Name);

            TempData["SuccessMessage"] =
                "Đổi ảnh thành công.";

            return RedirectToAction(
                nameof(Detail),
                new { id = model.Id });
        }
        catch (Exception ex)
        {
            _logger.LogWarning(
                ex,
                "Replace image failed. Supply={SupplyId}, User={User}",
                model.Id,
                User.Identity?.Name);

            var vm = await _service.GetImageModelAsync(model.Id);

            if (vm == null)
                return NotFound();

            ModelState.AddModelError("", ex.Message);

            return View(vm);
        }
    }
    // =====================================================
    // DELETE
    // =====================================================
    [HttpGet]
    [Authorize(Policy = "CanManageSupply")]
    public async Task<IActionResult> Delete(int id)
    {
        var model = await _service.GetDeleteModelAsync(id);

        return model == null
            ? NotFound()
            : View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "CanManageSupply")]
    public async Task<IActionResult> DeleteConfirmed(int id, string rowVersion)
    {
        try
        {
            var success = await _service.SoftDeleteAsync(
                id,
                Convert.FromBase64String(rowVersion));

            if (!success)
                return NotFound();

            _logger.LogWarning(
                "Supply {SupplyId} was soft deleted by {User}.",
                id,
                User.Identity?.Name);

            TempData["SuccessMessage"] =
                "Đã chuyển vật tư vào thùng rác.";

            return RedirectToAction(nameof(Trash));
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Delete failed. Supply={SupplyId}, User={User}.",
                id,
                User.Identity?.Name);

            TempData["ErrorMessage"] =
                "Có lỗi xảy ra khi xóa dữ liệu.";

            return RedirectToAction(nameof(Delete), new { id });
        }
    }
    
    // =====================================================
    // TRASH & RESTORE
    // =====================================================
    [HttpGet]
    [Authorize(Policy = "CanManageSupply")]
    public async Task<IActionResult> Trash()
    {
        _logger.LogInformation(
            "Trash viewed by {User}.",
            User.Identity?.Name ?? "Anonymous");
        return View(await _service.GetTrashAsync());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "CanManageSupply")]
    public async Task<IActionResult> Restore(int id)
    {
        var success =
            await _service.RestoreAsync(id);

        if (!success)
            return NotFound();

        _logger.LogInformation(
            "Supply {SupplyId} restored by {User}.",
            id,
            User.Identity?.Name);

        TempData["SuccessMessage"] =
            "Khôi phục vật tư thành công.";

        return RedirectToAction(nameof(Trash));
    }

    // =====================================================
    // ADJUST STOCK
    // =====================================================
    [HttpGet]
    [Authorize(Policy = "CanIssueSupply")]
    public async Task<IActionResult> AdjustStock(int id)
    {
        var model = await _service.GetByIdAsync(id);

        return model == null
            ? NotFound()
            : View(new SupplyAdjustQuantityViewModel
            {
                Id = model.Id,
                Name = model.Name
            });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "CanIssueSupply")]
    public async Task<IActionResult> AdjustQuantity(
        SupplyAdjustQuantityViewModel model)
    {
        var success =
            await _service.AdjustQuantityAsync(model);

        if (!success)
            return NotFound();

        _logger.LogInformation(
            "Supply {SupplyId} quantity changed to {Quantity} by {User}.",
            model.Id,
            model.Quantity,
            User.Identity?.Name);

        return RedirectToAction(nameof(Index));
    }

    // =====================================================
    // MAPPERS
    // =====================================================
    private static SupplyListItemViewModel MapToListItem(Supply s) => new()
    {
        Id = s.Id,
        Sku = s.SupplyCode,
        Name = s.Name,
        Category = s.SupplyCategory?.Name ?? "",
        UnitPrice = s.UnitPrice,
        Quantity = s.Quantity,
        MinStock = s.MinStock
    };
}