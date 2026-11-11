using GarageManagerApi.Models;

namespace GarageManagerApi.Repositories;

public interface ICarBrandRepository
{
    Task<CarBrand?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<CarBrand> Items, int Total)> GetPageAsync(
        int pageNumber, int pageSize, string? search, CancellationToken cancellationToken);
}
