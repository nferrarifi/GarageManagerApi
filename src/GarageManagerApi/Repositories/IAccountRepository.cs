using GarageManagerApi.Models;

namespace GarageManagerApi.Repositories;

public interface IAccountRepository
{
    Task<Account?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
