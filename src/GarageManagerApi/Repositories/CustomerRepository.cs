using GarageManagerApi.Data;
using GarageManagerApi.Models;
using Microsoft.EntityFrameworkCore;

namespace GarageManagerApi.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly ApplicationDbContext _context;

    public CustomerRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<(IReadOnlyList<CustomerReadRow> Items, int Total)> GetPageAsync(
        Guid accountId, int pageNumber, int pageSize, string? search, CancellationToken cancellationToken)
    {
        var query = ActiveCustomers(accountId).AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToUpperInvariant();
            query = query.Where(customer => customer.CustomerName.ToUpper().Contains(term));
        }

        var total = await query.CountAsync(cancellationToken);
        var offset = (long)(pageNumber - 1) * pageSize;
        if (offset >= total)
        {
            return (Array.Empty<CustomerReadRow>(), total);
        }

        var page = query.OrderBy(customer => customer.CustomerId).Skip((int)offset).Take(pageSize);
        var items = await page.Select(customer => new CustomerReadRow(
            customer,
            customer.Cars.Count(car => car.ArchivedAtUtc == null),
            _context.Orders.Count(order => order.CustomerId == customer.CustomerId))).ToListAsync(cancellationToken);
        return (items, total);
    }

    public Task<Customer?> GetByIdAsync(Guid accountId, int id, CancellationToken cancellationToken)
    {
        return ActiveCustomers(accountId).AsNoTracking()
            .SingleOrDefaultAsync(customer => customer.CustomerId == id, cancellationToken);
    }

    public async Task CreateAsync(Customer customer, CancellationToken cancellationToken)
    {
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> UpdateAsync(Customer customer, CancellationToken cancellationToken)
    {
        var affected = await ActiveCustomers(customer.AccountId)
            .Where(item => item.CustomerId == customer.CustomerId)
            .ExecuteUpdateAsync(update => update
                .SetProperty(item => item.CustomerName, customer.CustomerName)
                .SetProperty(item => item.IsBusiness, customer.IsBusiness)
                .SetProperty(item => item.PhoneNumber, customer.PhoneNumber)
                .SetProperty(item => item.Email, customer.Email), cancellationToken);
        return affected != 0;
    }

    public async Task<bool> ArchiveAsync(Guid accountId, int id, DateTimeOffset archivedAtUtc,
        CancellationToken cancellationToken)
    {
        var affected = await ActiveCustomers(accountId).Where(customer => customer.CustomerId == id)
            .ExecuteUpdateAsync(update => update.SetProperty(customer => customer.ArchivedAtUtc, archivedAtUtc),
                cancellationToken);
        return affected != 0;
    }

    private IQueryable<Customer> ActiveCustomers(Guid accountId)
    {
        return _context.Customers.Where(customer => customer.AccountId == accountId && customer.ArchivedAtUtc == null);
    }
}
