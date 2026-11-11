using GarageManagerApi.Contracts.Requests;
using GarageManagerApi.Contracts.Responses;

namespace GarageManagerApi.Services;

public interface ICarModelService
{
    Task<ServiceResult<PagedResult<CarModelResponse>>> GetAllAsync(
        int? brandId, PagedQueryRequest query, CancellationToken cancellationToken = default);
}
