using GarageManagerApi.Contracts.Requests;
using GarageManagerApi.Contracts.Responses;

namespace GarageManagerApi.Services;

public interface IAuthenticationService
{
    Task<ServiceResult<AccountResponse>> RegisterAsync(RegisterRequest request,
        CancellationToken cancellationToken = default);
    Task<ServiceResult<AuthenticationSession>> LoginAsync(LoginRequest request,
        CancellationToken cancellationToken = default);
}
