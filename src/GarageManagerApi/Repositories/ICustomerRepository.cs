using GarageManagerApi.Models;

namespace GarageManagerApi.Repositories;

public interface ICustomerRepository
{
    Task<(IReadOnlyList<CustomerReadRow> Items, int Total)> GetPageAsync(
        Guid accountId, int pageNumber, int pageSize, string? search, CancellationToken cancellationToken);
    Task<Customer?> GetByIdAsync(Guid accountId, int id, CancellationToken cancellationToken);
    Task CreateAsync(Customer customer, CancellationToken cancellationToken);
    Task<bool> UpdateAsync(Customer customer, CancellationToken cancellationToken);
    Task<bool> ArchiveAsync(Guid accountId, int id, DateTimeOffset archivedAtUtc, CancellationToken cancellationToken);
}
