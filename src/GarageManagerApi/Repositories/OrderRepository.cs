using System.Data;
using GarageManagerApi.Data;
using GarageManagerApi.Models;
using Microsoft.EntityFrameworkCore;

namespace GarageManagerApi.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly ApplicationDbContext _context;

    public OrderRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<(IReadOnlyList<Order> Items, int Total)> GetPageAsync(
        Guid accountId, int pageNumber, int pageSize, int? customerId = null,
        int? carId = null, int? orderStatusId = null, string? search = null, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(pageNumber, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(pageSize, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(pageSize, 100);

        var query = AccountOrders(accountId).AsNoTracking();
        if (customerId.HasValue)
        {
            query = query.Where(order => order.CustomerId == customerId.Value);
        }

        if (carId.HasValue)
        {
            query = query.Where(order => order.CarId == carId.Value);
        }

        if (orderStatusId.HasValue)
        {
            query = query.Where(order => order.OrderStatusId == orderStatusId.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToUpperInvariant();
            query = query.Where(order => order.Description != null && order.Description.ToUpper().Contains(term));
        }

        var total = await query.CountAsync(cancellationToken);
        var offset = (long)(pageNumber - 1) * pageSize;
        if (offset >= total)
        {
            return (Array.Empty<Order>(), total);
        }

        var items = await query.Include(order => order.OrderStatus)
            .OrderByDescending(order => order.OrderId).Skip((int)offset).Take(pageSize).ToListAsync(cancellationToken);
        return (items, total);
    }

    public Task<Order?> GetByIdAsync(Guid accountId, int orderId, CancellationToken cancellationToken)
    {
        var query = AccountOrders(accountId).AsNoTracking().AsSplitQuery()
            .Include(order => order.OrderStatus)
            .Include(order => order.Jobs)
            .Include(order => order.Parts);
        return query.SingleOrDefaultAsync(order => order.OrderId == orderId, cancellationToken);
    }

    public async Task<Order?> CreateAsync(Guid accountId, Order order, CancellationToken cancellationToken)
    {
        // Keep the ownership and archive checks valid until the order is saved.
        await using var transaction = await _context.Database
            .BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        var canOpenOrder = await _context.Cars.AnyAsync(car => car.CarId == order.CarId &&
            car.CustomerId == order.CustomerId && car.Customer.AccountId == accountId &&
            car.ArchivedAtUtc == null && car.Customer.ArchivedAtUtc == null, cancellationToken);
        if (!canOpenOrder)
        {
            return null;
        }

        var newOrder = new Order
        {
            CustomerId = order.CustomerId,
            CarId = order.CarId,
            OrderTotal = order.OrderTotal,
            Description = order.Description
        };
        _context.Orders.Add(newOrder);
        await _context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return newOrder;
    }

    public async Task<bool> UpdateAsync(Guid accountId, Order order, int expectedStatusId, CancellationToken cancellationToken)
    {
        var affected = await AccountOrders(accountId).Where(item =>
                item.OrderId == order.OrderId && item.OrderStatusId == expectedStatusId)
            .ExecuteUpdateAsync(update => update
                .SetProperty(item => item.OrderTotal, order.OrderTotal)
                .SetProperty(item => item.Description, order.Description)
                .SetProperty(item => item.OrderStatusId, order.OrderStatusId)
                .SetProperty(item => item.CompletedAtUtc, order.CompletedAtUtc), cancellationToken);
        return affected != 0;
    }

    public async Task<bool> CancelAsync(Guid accountId, int orderId, CancellationToken cancellationToken)
    {
        var affected = await AccountOrders(accountId)
            .Where(order => order.OrderId == orderId &&
                (order.OrderStatusId == OrderStatus.OpenId || order.OrderStatusId == OrderStatus.InProgressId))
            .ExecuteUpdateAsync(update => update
                .SetProperty(order => order.OrderStatusId, OrderStatus.CancelledId)
                .SetProperty(order => order.CompletedAtUtc, (DateTimeOffset?)null), cancellationToken);
        return affected != 0;
    }

    public async Task<IReadOnlyList<OrderStatus>> GetStatusesAsync(CancellationToken cancellationToken)
    {
        return await _context.OrderStatuses.AsNoTracking().OrderBy(status => status.OrderStatusId).ToListAsync(cancellationToken);
    }

    private IQueryable<Order> AccountOrders(Guid accountId)
    {
        return _context.Orders.Where(order => order.Customer.AccountId == accountId);
    }
}
