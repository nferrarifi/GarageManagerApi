namespace GarageManagerApi.Contracts.Responses;

public sealed record OrderJobResponse(int OrderJobId, string Description, decimal Cost, decimal Price);
