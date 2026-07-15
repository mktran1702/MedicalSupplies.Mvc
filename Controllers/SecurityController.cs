using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MedicalSupplies.Mvc.Services;

namespace MedicalSupplies.Mvc.Controllers;

[Authorize(Roles = "Admin")]
public class SecurityController : Controller
{
    private readonly IAuditLogService _service;

    public SecurityController(IAuditLogService service)
    {
        _service = service;
    }

    public async Task<IActionResult> Dashboard()
    {
        var vm = await _service.GetDashboardAsync();

        return View(vm);
    }
}