namespace GarageManagerApi.Contracts.Responses;

public sealed record CarResponse(int CarId, int CustomerId, int CarModelId, string LicensePlate,
    int? MileageKm, string? Color, string? Description);
