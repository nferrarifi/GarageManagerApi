using GarageManagerApi.Contracts.Requests;
using GarageManagerApi.Contracts.Responses;

namespace GarageManagerApi.Services;

public interface ICarService
{
    Task<ServiceResult<PagedResult<CarDetailResponse>>> GetAllAsync(Guid accountId, CarQueryRequest query, CancellationToken cancellationToken);
    Task<ServiceResult<CarDetailResponse>> GetByIdAsync(Guid accountId, int id, CancellationToken cancellationToken);
    Task<ServiceResult<CarResponse>> CreateAsync(Guid accountId, CreateCarRequest request, CancellationToken cancellationToken);
    Task<ServiceResult<CarResponse>> UpdateAsync(Guid accountId, int id, CarRequest request, CancellationToken cancellationToken);
    Task<ServiceResult<bool>> DeleteAsync(Guid accountId, int id, CancellationToken cancellationToken);
}
