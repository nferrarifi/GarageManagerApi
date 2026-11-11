using GarageManagerApi.Contracts.Requests;
using GarageManagerApi.Contracts.Responses;

namespace GarageManagerApi.Services;

public interface ICarBrandService
{
    Task<ServiceResult<CarBrandResponse>> GetByIdAsync(
        int id, CancellationToken cancellationToken = default);

    Task<ServiceResult<PagedResult<CarBrandResponse>>> GetAllAsync(
        PagedQueryRequest query, CancellationToken cancellationToken = default);
}
