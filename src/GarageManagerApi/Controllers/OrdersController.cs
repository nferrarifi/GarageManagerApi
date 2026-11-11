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
public class OrdersController : BaseApiController
{
    private readonly IOrderService _service;

    public OrdersController(IOrderService service)
    {
        _service = service;
    }

    private Guid AccountId
    {
        get { return Guid.Parse(User.FindFirst("sub")!.Value); }
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<OrderResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult> GetAll([FromQuery] OrderQueryRequest query, CancellationToken cancellationToken)
    {
        var result = await _service.GetAllAsync(AccountId, query, cancellationToken);
        return HandleServiceResult(result);
    }

    [HttpGet("statuses")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<OrderStatusResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult> GetStatuses(CancellationToken cancellationToken)
    {
        var result = await _service.GetStatusesAsync(cancellationToken);
        return HandleServiceResult(result);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<OrderDetailResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<OrderDetailResponse>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _service.GetByIdAsync(AccountId, id, cancellationToken);
        return HandleServiceResult(result);
    }

    [HttpPost]
    [Authorize(Policy = AccessPolicies.CanWrite)]
    [ProducesResponseType(typeof(ApiResponse<OrderResponse>), StatusCodes.Status201Created)]
    public async Task<ActionResult> Create(CreateOrderRequest request, CancellationToken cancellationToken)
    {
        var result = await _service.CreateAsync(AccountId, request, cancellationToken);
        return HandleCreatedServiceResult(result, nameof(GetById), order => new { id = order.OrderId });
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = AccessPolicies.CanWrite)]
    [ProducesResponseType(typeof(ApiResponse<OrderResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult> Update(int id, UpdateOrderRequest request, CancellationToken cancellationToken)
    {
        var result = await _service.UpdateAsync(AccountId, id, request, cancellationToken);
        return HandleServiceResult(result);
    }

    [HttpPost("{id:int}/cancel")]
    [Authorize(Policy = AccessPolicies.CanDelete)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult> Cancel(int id, CancellationToken cancellationToken)
    {
        var result = await _service.CancelAsync(AccountId, id, cancellationToken);
        return HandleNoContentServiceResult(result);
    }
}
