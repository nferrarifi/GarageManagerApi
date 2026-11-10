using GarageManagerApi.Models;

namespace GarageManagerApi.Services;

public interface IRefreshSessionService
{
    Task<AuthenticationSession> CreateAsync(Account account, CancellationToken cancellationToken);
    Task<ServiceResult<AuthenticationSession>> RefreshAsync(string? token, CancellationToken cancellationToken);
    Task LogoutAsync(string? token, CancellationToken cancellationToken);
}
