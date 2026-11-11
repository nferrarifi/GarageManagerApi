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
public class CarsController : BaseApiController
{
    // The JWT validator requires a single, valid account UUID in the subject claim.
    private Guid AccountId
    {
        get { return Guid.Parse(User.FindFirst("sub")!.Value); }
    }

    private readonly ICarService _service;

    public CarsController(ICarService service)
    {
        _service = service;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<CarDetailResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult> GetAll([FromQuery] CarQueryRequest query, CancellationToken cancellationToken)
    {
        var result = await _service.GetAllAsync(AccountId, query, cancellationToken);
        return HandleServiceResult(result);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<CarDetailResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<CarDetailResponse>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _service.GetByIdAsync(AccountId, id, cancellationToken);
        return HandleServiceResult(result);
    }

    [HttpPost]
    [Authorize(Policy = AccessPolicies.CanWrite)]
    [ProducesResponseType(typeof(ApiResponse<CarResponse>), StatusCodes.Status201Created)]
    public async Task<ActionResult> Create(CreateCarRequest request, CancellationToken cancellationToken)
    {
        var result = await _service.CreateAsync(AccountId, request, cancellationToken);
        return HandleCreatedServiceResult(result,
            nameof(GetById), car => new { id = car.CarId });
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = AccessPolicies.CanWrite)]
    [ProducesResponseType(typeof(ApiResponse<CarResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<CarResponse>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult> Update(int id, CarRequest request, CancellationToken cancellationToken)
    {
        var result = await _service.UpdateAsync(AccountId, id, request, cancellationToken);
        return HandleServiceResult(result);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = AccessPolicies.CanDelete)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await _service.DeleteAsync(AccountId, id, cancellationToken);
        return HandleNoContentServiceResult(result);
    }
}
