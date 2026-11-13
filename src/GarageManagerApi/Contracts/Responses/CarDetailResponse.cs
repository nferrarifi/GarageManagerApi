namespace GarageManagerApi.Contracts.Responses;

public sealed record CarDetailResponse(int CarId, int CustomerId, int CarModelId, string LicensePlate,
    int? Year, int? MileageKm, string? Color, string? Description, string CarModelName, int CarBrandId, string CarBrandName, int OrderCount)
    : CarResponse(CarId, CustomerId, CarModelId, LicensePlate, Year, MileageKm, Color, Description);
