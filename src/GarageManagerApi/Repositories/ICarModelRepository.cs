using GarageManagerApi.Models;

namespace GarageManagerApi.Repositories;

public interface ICarModelRepository
{
    Task<IReadOnlyList<CarModel>> GetByBrandIdAsync(
        int brandId, CancellationToken cancellationToken = default);
}
