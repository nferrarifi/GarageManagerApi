using System.ComponentModel.DataAnnotations;
using GarageManagerApi.Contracts.Requests;
using GarageManagerApi.Contracts.Responses;
using GarageManagerApi.Models;
using GarageManagerApi.Repositories;

namespace GarageManagerApi.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _repository;
    private readonly TimeProvider _time;

    public OrderService(IOrderRepository repository, TimeProvider time)
    {
        _repository = repository;
        _time = time;
    }

    public async Task<ServiceResult<PagedResult<OrderResponse>>> GetAllAsync(
        Guid accountId, OrderQueryRequest query, CancellationToken cancellationToken)
    {
        var error = GetValidationError(query);
        if (error is not null)
        {
            return new(false, error, errorType: ServiceErrorType.Validation);
        }

        var (orders, total) = await _repository.GetPageAsync(accountId, query.PageNumber, query.PageSize,
            query.CustomerId, query.CarId, query.OrderStatusId, query.Search, cancellationToken);
        var items = orders.Select(order => ToResponse(order, order.OrderStatus.OrderStatusName)).ToList();
        return new(true, data: PagedResult<OrderResponse>.Create(items, total, query.PageNumber, query.PageSize));
    }

    public async Task<ServiceResult<OrderDetailResponse>> GetByIdAsync(Guid accountId, int id, CancellationToken cancellationToken)
    {
        var order = await _repository.GetByIdAsync(accountId, id, cancellationToken);
        if (order is null)
        {
            return NotFound<OrderDetailResponse>();
        }

        var jobs = order.Jobs.OrderBy(job => job.OrderJobId)
            .Select(job => new OrderJobResponse(job.OrderJobId, job.Description, job.Cost, job.Price)).ToList();
        var parts = order.Parts.OrderBy(part => part.OrderPartId)
            .Select(part => new OrderPartResponse(part.OrderPartId, part.Description, part.Quantity, part.UnitCost, part.UnitPrice)).ToList();
        return new(true, data: new OrderDetailResponse(order.OrderId, order.CustomerId, order.CarId, order.OrderStatusId,
            order.OrderStatus.OrderStatusName, order.OrderTotal, order.OpenedAtUtc, order.CompletedAtUtc, order.Description, jobs, parts));
    }

    public async Task<ServiceResult<OrderResponse>> CreateAsync(Guid accountId, CreateOrderRequest request,
        CancellationToken cancellationToken)
    {
        var error = GetOrderValidationError(request);
        if (error is not null)
        {
            return new(false, error, errorType: ServiceErrorType.Validation);
        }

        var order = new Order
        {
            CustomerId = request.CustomerId,
            CarId = request.CarId,
            OrderTotal = request.OrderTotal!.Value,
            Description = NormalizeDescription(request.Description)
        };
        var created = await _repository.CreateAsync(accountId, order, cancellationToken);
        if (created is null)
        {
            return new(false, "Active car and customer combination not found.", errorType: ServiceErrorType.NotFound);
        }

        return new(true, data: ToResponse(created, "Open"));
    }

    public async Task<ServiceResult<OrderResponse>> UpdateAsync(Guid accountId, int id, UpdateOrderRequest request,
        CancellationToken cancellationToken)
    {
        var error = GetOrderValidationError(request);
        if (error is not null)
        {
            return new(false, error, errorType: ServiceErrorType.Validation);
        }

        if (request.OrderStatusId == OrderStatus.CancelledId)
        {
            return new(false, "Use the cancellation operation to cancel an order.", errorType: ServiceErrorType.Validation);
        }

        var order = await _repository.GetByIdAsync(accountId, id, cancellationToken);
        if (order is null)
        {
            return NotFound<OrderResponse>();
        }

        if (order.OrderStatusId == OrderStatus.CancelledId)
        {
            return new(false, "Cancelled orders cannot be edited.", errorType: ServiceErrorType.Conflict);
        }

        var statuses = await _repository.GetStatusesAsync(cancellationToken);
        var status = statuses.SingleOrDefault(item => item.OrderStatusId == request.OrderStatusId);
        if (status is null)
        {
            return new(false, "Order status not found.", errorType: ServiceErrorType.Validation);
        }

        var previousStatusId = order.OrderStatusId;
        order.OrderTotal = request.OrderTotal!.Value;
        order.Description = NormalizeDescription(request.Description);
        order.OrderStatusId = status.OrderStatusId;
        order.CompletedAtUtc = status.OrderStatusId == OrderStatus.CompletedId
            ? order.CompletedAtUtc ?? _time.GetUtcNow()
            : null;

        var updated = await _repository.UpdateAsync(accountId, order, previousStatusId, cancellationToken);
        if (!updated)
        {
            return new(false, "The order changed. Reload it and try again.", errorType: ServiceErrorType.Conflict);
        }

        return new(true, data: ToResponse(order, status.OrderStatusName));
    }

    public async Task<ServiceResult<bool>> CancelAsync(Guid accountId, int id, CancellationToken cancellationToken)
    {
        if (await _repository.CancelAsync(accountId, id, cancellationToken))
        {
            return new(true);
        }

        var order = await _repository.GetByIdAsync(accountId, id, cancellationToken);
        if (order is null)
        {
            return NotFound<bool>();
        }

        if (order.OrderStatusId == OrderStatus.CancelledId)
        {
            return new(true);
        }

        return new(false, "Only open or in-progress orders can be cancelled.", errorType: ServiceErrorType.Conflict);
    }

    public async Task<ServiceResult<IReadOnlyList<OrderStatusResponse>>> GetStatusesAsync(CancellationToken cancellationToken)
    {
        var statuses = await _repository.GetStatusesAsync(cancellationToken);
        var items = statuses.Select(status => new OrderStatusResponse(status.OrderStatusId, status.OrderStatusName)).ToList();
        return new(true, data: items);
    }

    private static string? GetOrderValidationError(OrderRequest request)
    {
        var error = GetValidationError(request);
        if (error is not null)
        {
            return error;
        }

        var total = request.OrderTotal!.Value;
        if (total < 0 || total > 9999999999999999.99m || decimal.Round(total, 2) != total)
        {
            return "Order total must be nonnegative and fit the supported amount range with up to two decimal places.";
        }

        return null;
    }

    private static string? GetValidationError(object request)
    {
        var errors = new List<ValidationResult>();
        Validator.TryValidateObject(request, new ValidationContext(request), errors, validateAllProperties: true);
        return errors.FirstOrDefault()?.ErrorMessage;
    }

    private static string? NormalizeDescription(string? description)
    {
        return string.IsNullOrWhiteSpace(description) ? null : description.Trim();
    }

    private static OrderResponse ToResponse(Order order, string statusName)
    {
        return new OrderResponse(order.OrderId, order.CustomerId, order.CarId, order.OrderStatusId, statusName,
            order.OrderTotal, order.OpenedAtUtc, order.CompletedAtUtc, order.Description);
    }

    private static ServiceResult<T> NotFound<T>()
    {
        return new(false, "Order not found.", errorType: ServiceErrorType.NotFound);
    }
}
