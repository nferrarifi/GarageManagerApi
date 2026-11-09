using GarageManagerApi.Contracts.Responses;

namespace GarageManagerApi.Services;

public interface ICarModelService
{
    Task<ServiceResult<IReadOnlyList<CarModelResponse>>> GetByBrandIdAsync(
        int brandId, CancellationToken cancellationToken = default);
}
