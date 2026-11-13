using GarageManagerApi.Contracts.Requests;
using GarageManagerApi.Contracts.Responses;

namespace GarageManagerApi.Services;

public interface ICustomerService
{
    Task<ServiceResult<PagedResult<CustomerListItemResponse>>> GetAllAsync(Guid accountId, PagedQueryRequest page, CancellationToken cancellationToken);
    Task<ServiceResult<CustomerResponse>> GetByIdAsync(Guid accountId, int id, CancellationToken cancellationToken);
    Task<ServiceResult<CustomerResponse>> CreateAsync(Guid accountId, CustomerRequest request, CancellationToken cancellationToken);
    Task<ServiceResult<CustomerResponse>> UpdateAsync(Guid accountId, int id, CustomerRequest request, CancellationToken cancellationToken);
    Task<ServiceResult<bool>> DeleteAsync(Guid accountId, int id, CancellationToken cancellationToken);
}
