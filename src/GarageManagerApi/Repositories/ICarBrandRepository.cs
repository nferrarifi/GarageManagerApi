using GarageManagerApi.Models;

namespace GarageManagerApi.Repositories;

public interface ICarBrandRepository
{
    Task<CarBrand?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CarBrand>> GetAllAsync(CancellationToken cancellationToken = default);
}
