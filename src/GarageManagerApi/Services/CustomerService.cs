using GarageManagerApi.Contracts.Requests;
using GarageManagerApi.Contracts.Responses;
using GarageManagerApi.Models;
using GarageManagerApi.Repositories;

namespace GarageManagerApi.Services;

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _repository;
    private readonly TimeProvider _time;

    public CustomerService(ICustomerRepository repository, TimeProvider time)
    {
        _repository = repository;
        _time = time;
    }

    public async Task<ServiceResult<PagedResult<CustomerListItemResponse>>> GetAllAsync(
        Guid accountId, PagedQueryRequest page, CancellationToken cancellationToken)
    {
        if (page.PageNumber < 1 || page.PageSize is < 1 or > 100)
        {
            return new(false, "Page number must be positive and page size must be between 1 and 100.", errorType: ServiceErrorType.Validation);
        }

        var (items, total) = await _repository.GetPageAsync(accountId, page.PageNumber, page.PageSize, page.Search, cancellationToken);

        var customers = items.Select(row => new CustomerListItemResponse(row.Customer.CustomerId,
            row.Customer.CustomerName, row.Customer.IsBusiness, row.Customer.PhoneNumber, row.Customer.Email,
            row.VehicleCount, row.OrderCount)).ToList();
        return new(true, data: PagedResult<CustomerListItemResponse>.Create(customers, total, page.PageNumber, page.PageSize));
    }

    public async Task<ServiceResult<CustomerResponse>> GetByIdAsync(Guid accountId, int id,
        CancellationToken cancellationToken)
    {
        var customer = await _repository.GetByIdAsync(accountId, id, cancellationToken);
        return customer is null ? NotFound<CustomerResponse>() : new(true, data: ToResponse(customer));
    }

    public async Task<ServiceResult<CustomerResponse>> CreateAsync(Guid accountId, CustomerRequest request,
        CancellationToken cancellationToken)
    {
        var customer = ToCustomer(accountId, request);
        await _repository.CreateAsync(customer, cancellationToken);
        return new(true, data: ToResponse(customer));
    }

    public async Task<ServiceResult<CustomerResponse>> UpdateAsync(Guid accountId, int id, CustomerRequest request,
        CancellationToken cancellationToken)
    {
        var customer = ToCustomer(accountId, request);
        customer.CustomerId = id;
        return await _repository.UpdateAsync(customer, cancellationToken) ? new(true, data: ToResponse(customer)) : NotFound<CustomerResponse>();
    }

    public async Task<ServiceResult<bool>> DeleteAsync(Guid accountId, int id, CancellationToken cancellationToken)
    {
        return await _repository.ArchiveAsync(accountId, id, _time.GetUtcNow(), cancellationToken) ? new(true) : NotFound<bool>();
    }

    private static Customer ToCustomer(Guid accountId, CustomerRequest request)
    {
        return new Customer
        {
            AccountId = accountId,
            CustomerName = request.CustomerName.Trim(),
            IsBusiness = request.IsBusiness,
            PhoneNumber = TrimOptional(request.PhoneNumber),
            Email = request.Email
        };
    }

    private static string? TrimOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    private static CustomerResponse ToResponse(Customer customer)
    {
        return new CustomerResponse(customer.CustomerId, customer.CustomerName, customer.IsBusiness, customer.PhoneNumber, customer.Email);
    }

    private static ServiceResult<T> NotFound<T>()
    {
        return new ServiceResult<T>(false, "Customer not found.", errorType: ServiceErrorType.NotFound);
    }
}
