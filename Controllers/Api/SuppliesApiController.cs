using Microsoft.AspNetCore.Mvc;
using MedicalSupplies.Mvc.Services;

namespace MedicalSupplies.Mvc.Controllers.Api;

[ApiController]
[Route("api/supplies")]
public class SuppliesApiController : ControllerBase
{
    private readonly ISupplyService _supplyService;

    public SuppliesApiController(ISupplyService supplyService) => _supplyService = supplyService;

    [HttpGet("{id}")]
    public async Task<IActionResult> GetSupply(int id)
    {
        var supply = await _supplyService.GetByIdAsync(id);
        if (supply == null)
        {
            return Problem(
                title: "Vật tư không tồn tại",
                detail: $"Hệ thống không tìm thấy vật tư y tế với ID {id}.",
                statusCode: StatusCodes.Status404NotFound,
                instance: HttpContext.Request.Path
            );
        }
        return Ok(supply);
    }
}