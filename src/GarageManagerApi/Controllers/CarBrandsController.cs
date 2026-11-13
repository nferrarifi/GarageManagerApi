using GarageManagerApi.Contracts.Requests;
using GarageManagerApi.Contracts.Responses;
using GarageManagerApi.Authorization;
using GarageManagerApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GarageManagerApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = AccessPolicies.ReadOnly)]
public class CarBrandsController : BaseApiController
{
    private readonly ICarBrandService _service;

    public CarBrandsController(ICarBrandService service)
    {
        _service = service;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<CarBrandResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult> GetAll([FromQuery] CatalogQueryRequest query, CancellationToken cancellationToken)
    {
        var result = await _service.GetAllAsync(query, cancellationToken);
        return HandleServiceResult(result);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<CarBrandResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<CarBrandResponse>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _service.GetByIdAsync(id, cancellationToken);
        return HandleServiceResult(result);
    }
}
