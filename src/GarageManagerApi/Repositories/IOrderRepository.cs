using GarageManagerApi.Models;

namespace GarageManagerApi.Repositories;

public interface IOrderRepository
{
    Task<(IReadOnlyList<Order> Items, int Total)> GetPageAsync(
        Guid accountId, int pageNumber, int pageSize, int? customerId = null,
        int? carId = null, int? orderStatusId = null, string? search = null, CancellationToken cancellationToken = default);

    Task<Order?> GetByIdAsync(Guid accountId, int orderId, CancellationToken cancellationToken);
    Task<Order?> CreateAsync(Guid accountId, Order order, CancellationToken cancellationToken);
    Task<bool> UpdateAsync(Guid accountId, Order order, int expectedStatusId, CancellationToken cancellationToken);
    Task<bool> CancelAsync(Guid accountId, int orderId, CancellationToken cancellationToken);
    Task<IReadOnlyList<OrderStatus>> GetStatusesAsync(CancellationToken cancellationToken);
}
