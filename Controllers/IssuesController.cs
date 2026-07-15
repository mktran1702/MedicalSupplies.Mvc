using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MedicalSupplies.Mvc.Repositories;
using MedicalSupplies.Mvc.Services;
using MedicalSupplies.Mvc.ViewModels;

namespace MedicalSupplies.Mvc.Controllers;

[Authorize(Policy = "CanIssueSupply")]
public class IssuesController : Controller
{
    private readonly ISupplyRepository _supplyRepository;
    private readonly IIssueService _issueService;

    public IssuesController(
        ISupplyRepository supplyRepository,
        IIssueService issueService)
    {
        _supplyRepository = supplyRepository;
        _issueService = issueService;
    }

    // =====================================================
    // CREATE ISSUE
    // =====================================================

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var supplies = await _supplyRepository.GetAllReadOnlyAsync();

        ViewBag.Supplies = new SelectList(
            supplies,
            "Id",
            "Name");

        return View(new IssueCreateViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        IssueCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await LoadSupplies();

            return View(model);
        }

        var success =
            await _issueService.CreateIssueAsync(model);

        if (!success)
        {
            ModelState.AddModelError(
                "",
                "Không đủ số lượng vật tư trong kho hoặc dữ liệu không hợp lệ.");

            await LoadSupplies();

            return View(model);
        }

        TempData["SuccessMessage"] =
            "Xuất vật tư thành công.";

        return RedirectToAction(
            "Index",
            "Supplies");
    }

    // =====================================================
    // PRIVATE METHODS
    // =====================================================

    private async Task LoadSupplies()
    {
        var supplies =
            await _supplyRepository.GetAllReadOnlyAsync();

        ViewBag.Supplies =
            new SelectList(
                supplies,
                "Id",
                "Name");
    }
}