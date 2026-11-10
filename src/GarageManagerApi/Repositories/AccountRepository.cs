using GarageManagerApi.Data;
using GarageManagerApi.Models;
using Microsoft.EntityFrameworkCore;

namespace GarageManagerApi.Repositories;

public class AccountRepository : IAccountRepository
{
    private readonly ApplicationDbContext _context;
    public AccountRepository(ApplicationDbContext context) => _context = context;

    public Task<Account?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _context.Accounts.AsNoTracking().Include(account => account.AccessLevel)
            .SingleOrDefaultAsync(account => account.Id == id, cancellationToken);
}
