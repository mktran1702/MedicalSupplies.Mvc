using Microsoft.AspNetCore.Mvc;
using MedicalSupplies.Mvc.Services;

namespace MedicalSupplies.Mvc.Controllers.Api;

[ApiController]
[Route("api/supplies")]
public class SuppliesApiController : ControllerBase
{
    private readonly ISupplyService _service;

    public SuppliesApiController(ISupplyService service)
    {
        _service = service;
    }

    //=====================================================
    // GET BY ID
    //=====================================================

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetSupply(int id)
    {
        var supply = await _service.GetByIdAsync(id);

        if (supply == null)
        {
            return Problem(
                title: "Không tìm thấy vật tư",
                detail: $"Không tồn tại vật tư có ID = {id}.",
                statusCode: StatusCodes.Status404NotFound,
                instance: HttpContext.Request.Path);
        }

        return Ok(supply);
    }

    //=====================================================
    // SEARCH
    //=====================================================

    [HttpGet("search")]
    public IActionResult Search(
        string? keyword,
        decimal? minPrice)
    {
        if (string.IsNullOrWhiteSpace(keyword))
        {
            ModelState.AddModelError(
                nameof(keyword),
                "Keyword không được để trống.");
        }

        if (minPrice < 0)
        {
            ModelState.AddModelError(
                nameof(minPrice),
                "Giá phải lớn hơn hoặc bằng 0.");
        }

        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var result = _service.Search(
            keyword,
            minPrice,
            null);

        return Ok(result);
    }
}