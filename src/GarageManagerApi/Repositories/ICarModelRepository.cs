using GarageManagerApi.Models;

namespace GarageManagerApi.Repositories;

public interface ICarModelRepository
{
    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken);

    Task<(IReadOnlyList<CarModel> Items, int Total)> GetPageAsync(
        int? brandId, int pageNumber, int pageSize, string? search, CancellationToken cancellationToken);
}
