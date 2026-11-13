namespace GarageManagerApi.Contracts.Responses;

public sealed record CustomerListItemResponse(int CustomerId, string CustomerName, bool IsBusiness,
    string? PhoneNumber, string? Email, int VehicleCount, int OrderCount)
    : CustomerResponse(CustomerId, CustomerName, IsBusiness, PhoneNumber, Email);
