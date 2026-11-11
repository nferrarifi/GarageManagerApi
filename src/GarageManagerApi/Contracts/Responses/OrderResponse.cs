namespace GarageManagerApi.Contracts.Responses;

public record OrderResponse(int OrderId, int CustomerId, int CarId, int OrderStatusId,
    string OrderStatusName, decimal OrderTotal, DateTimeOffset OpenedAtUtc,
    DateTimeOffset? CompletedAtUtc, string? Description);
