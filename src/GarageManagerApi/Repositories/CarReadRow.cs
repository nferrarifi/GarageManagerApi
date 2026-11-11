using GarageManagerApi.Models;

namespace GarageManagerApi.Repositories;

public sealed record CarReadRow(Car Car, string CarModelName, int CarBrandId, string CarBrandName, int OrderCount);
