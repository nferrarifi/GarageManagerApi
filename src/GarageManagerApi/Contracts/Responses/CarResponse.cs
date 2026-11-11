namespace GarageManagerApi.Contracts.Responses;

public record CarResponse(int CarId, int CustomerId, int CarModelId, string LicensePlate,
    int? MileageKm, string? Color, string? Description);
