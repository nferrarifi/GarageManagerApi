using GarageManagerApi.Authorization;
using GarageManagerApi.Contracts.Responses;
using GarageManagerApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GarageManagerApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = AccessPolicies.ReadOnly)]
public class CarModelsController : BaseApiController
{
    private readonly ICarModelService _service;

    public CarModelsController(ICarModelService service)
    {
        _service = service;
    }

    [HttpGet("brand/{brandId:int}")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<CarModelResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<CarModelResponse>>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult> GetByBrandId(int brandId, CancellationToken cancellationToken)
    {
        var result = await _service.GetByBrandIdAsync(brandId, cancellationToken);
        return HandleServiceResult(result);
    }
}
