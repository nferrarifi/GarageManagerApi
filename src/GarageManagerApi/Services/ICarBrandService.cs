using GarageManagerApi.Contracts.Responses;

namespace GarageManagerApi.Services;

public interface ICarBrandService
{
    Task<ServiceResult<CarBrandResponse>> GetByIdAsync(
        int id, CancellationToken cancellationToken = default);

    Task<ServiceResult<IReadOnlyList<CarBrandResponse>>> GetAllAsync(
        CancellationToken cancellationToken = default);
}
