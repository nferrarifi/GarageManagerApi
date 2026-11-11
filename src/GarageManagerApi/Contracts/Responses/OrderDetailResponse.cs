namespace GarageManagerApi.Contracts.Responses;

public sealed record OrderDetailResponse(int OrderId, int CustomerId, int CarId, int OrderStatusId,
    string OrderStatusName, decimal OrderTotal, DateTimeOffset OpenedAtUtc,
    DateTimeOffset? CompletedAtUtc, string? Description, IReadOnlyList<OrderJobResponse> Jobs,
    IReadOnlyList<OrderPartResponse> Parts)
    : OrderResponse(OrderId, CustomerId, CarId, OrderStatusId, OrderStatusName, OrderTotal,
        OpenedAtUtc, CompletedAtUtc, Description);
