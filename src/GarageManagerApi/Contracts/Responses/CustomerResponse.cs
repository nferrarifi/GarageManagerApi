namespace GarageManagerApi.Contracts.Responses;

public sealed record CustomerResponse(int CustomerId, string CustomerName, bool IsBusiness,
    string? PhoneNumber, string? Email);
