using GarageManagerApi.Models;

namespace GarageManagerApi.Repositories;

public interface ICarRepository
{
    Task<(IReadOnlyList<CarReadRow> Items, int Total)> GetPageAsync(
        Guid accountId, int pageNumber, int pageSize, int? customerId = null,
        int? carModelId = null, int? carBrandId = null, string? licensePlate = null,
        CancellationToken cancellationToken = default);

    Task<Car?> GetByIdAsync(Guid accountId, int carId, CancellationToken cancellationToken);
    Task<CarReadRow?> GetDetailAsync(Guid accountId, int carId, CancellationToken cancellationToken);
    Task<Car?> CreateAsync(Guid accountId, Car car, CancellationToken cancellationToken);
    Task<bool> UpdateAsync(Guid accountId, Car car, CancellationToken cancellationToken);
    Task<bool> ArchiveAsync(Guid accountId, int carId, DateTimeOffset archivedAtUtc, CancellationToken cancellationToken);
}
