namespace GarageManagerApi.Contracts.Responses;

public sealed record OrderPartResponse(int OrderPartId, string Description, int Quantity, decimal UnitCost, decimal UnitPrice);
