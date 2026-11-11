using GarageManagerApi.Contracts.Requests;
using GarageManagerApi.Contracts.Responses;

namespace GarageManagerApi.Services;

public interface IOrderService
{
    Task<ServiceResult<PagedResult<OrderResponse>>> GetAllAsync(Guid accountId, OrderQueryRequest query, CancellationToken cancellationToken);
    Task<ServiceResult<OrderDetailResponse>> GetByIdAsync(Guid accountId, int id, CancellationToken cancellationToken);
    Task<ServiceResult<OrderResponse>> CreateAsync(Guid accountId, CreateOrderRequest request, CancellationToken cancellationToken);
    Task<ServiceResult<OrderResponse>> UpdateAsync(Guid accountId, int id, UpdateOrderRequest request, CancellationToken cancellationToken);
    Task<ServiceResult<bool>> CancelAsync(Guid accountId, int id, CancellationToken cancellationToken);
    Task<ServiceResult<IReadOnlyList<OrderStatusResponse>>> GetStatusesAsync(CancellationToken cancellationToken);
}
