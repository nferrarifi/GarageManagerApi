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
public class CustomersController : BaseApiController
{
    // The JWT validator requires a single, valid account UUID in the subject claim.
    private Guid AccountId
    {
        get { return Guid.Parse(User.FindFirst("sub")!.Value); }
    }

    private readonly ICustomerService _service;

    public CustomersController(ICustomerService service)
    {
        _service = service;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<CustomerListItemResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult> GetAll([FromQuery] PagedQueryRequest page, CancellationToken cancellationToken)
    {
        var result = await _service.GetAllAsync(AccountId, page, cancellationToken);
        return HandleServiceResult(result);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<CustomerResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<CustomerResponse>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _service.GetByIdAsync(AccountId, id, cancellationToken);
        return HandleServiceResult(result);
    }

    [HttpPost]
    [Authorize(Policy = AccessPolicies.CanWrite)]
    [ProducesResponseType(typeof(ApiResponse<CustomerResponse>), StatusCodes.Status201Created)]
    public async Task<ActionResult> Create(CustomerRequest request, CancellationToken cancellationToken)
    {
        var result = await _service.CreateAsync(AccountId, request, cancellationToken);
        return HandleCreatedServiceResult(result,
            nameof(GetById), customer => new { id = customer.CustomerId });
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = AccessPolicies.CanWrite)]
    [ProducesResponseType(typeof(ApiResponse<CustomerResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<CustomerResponse>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult> Update(int id, CustomerRequest request, CancellationToken cancellationToken)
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
