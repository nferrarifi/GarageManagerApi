using GarageManagerApi.Models;

namespace GarageManagerApi.Repositories;

public interface IRefreshSessionRepository
{
    Task CreateAsync(RefreshSession session, RefreshToken token, CancellationToken cancellationToken);
    Task<RefreshSession?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<RefreshSession?> RotateAsync(string tokenHash, RefreshToken replacement,
        DateTimeOffset now, CancellationToken cancellationToken);
    Task RevokeAsync(string tokenHash, DateTimeOffset now, CancellationToken cancellationToken);
}
