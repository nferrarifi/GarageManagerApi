using GarageManagerApi.Authorization;
using GarageManagerApi.Contracts.Requests;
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

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<CarModelResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<CarModelResponse>>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult> GetAll([FromQuery] int? brandId, [FromQuery] PagedQueryRequest query, CancellationToken cancellationToken)
    {
        var result = await _service.GetAllAsync(brandId, query, cancellationToken);
        return HandleServiceResult(result);
    }

    [HttpGet("brand/{brandId:int}")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<CarModelResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<CarModelResponse>>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult> GetByBrandId(int brandId, [FromQuery] PagedQueryRequest query, CancellationToken cancellationToken)
    {
        var result = await _service.GetAllAsync(brandId, query, cancellationToken);
        return HandleServiceResult(result);
    }
}
