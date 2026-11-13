using GarageManagerApi.Models;

namespace GarageManagerApi.Repositories;

public sealed record CustomerReadRow(Customer Customer, int VehicleCount, int OrderCount);
