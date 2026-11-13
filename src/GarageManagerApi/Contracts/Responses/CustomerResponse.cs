namespace GarageManagerApi.Contracts.Responses;

public record CustomerResponse(int CustomerId, string CustomerName, bool IsBusiness,
    string? PhoneNumber, string? Email);
