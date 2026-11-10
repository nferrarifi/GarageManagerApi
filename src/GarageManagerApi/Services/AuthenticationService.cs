using GarageManagerApi.Authentication;
using GarageManagerApi.Contracts.Requests;
using GarageManagerApi.Contracts.Responses;
using GarageManagerApi.Models;
using GarageManagerApi.Repositories;
using Microsoft.AspNetCore.Identity;

namespace GarageManagerApi.Services;

public class AuthenticationService : IAuthenticationService
{
    private readonly UserManager<Account> _users;
    private readonly IAccountRepository _accounts;
    private readonly IRefreshSessionService _sessions;

    public AuthenticationService(UserManager<Account> users, IAccountRepository accounts,
        IRefreshSessionService sessions)
    {
        _users = users;
        _accounts = accounts;
        _sessions = sessions;
    }

    public async Task<ServiceResult<AccountResponse>> RegisterAsync(RegisterRequest request,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var email = request.Email.Trim();
        // Account ID and access level are server-controlled; neither comes from the request.
        var account = new Account { Email = email, UserName = email };
        var result = await _users.CreateAsync(account, request.Password);
        if (!result.Succeeded)
        {
            var duplicate = result.Errors.Any(error => error.Code is "DuplicateEmail" or "DuplicateUserName");
            return new ServiceResult<AccountResponse>(false,
                duplicate ? "An account with this email already exists." :
                    string.Join(" ", result.Errors.Select(error => error.Description)),
                errorType: duplicate ? ServiceErrorType.Conflict : ServiceErrorType.Validation);
        }

        return new ServiceResult<AccountResponse>(true, data: new AccountResponse(account.Id, email));
    }

    public async Task<ServiceResult<AuthenticationSession>> LoginAsync(LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var account = await _users.FindByEmailAsync(request.Email.Trim());
        if (account is null || account.TwoFactorEnabled || await _users.IsLockedOutAsync(account))
            return InvalidCredentials();

        if (!await _users.CheckPasswordAsync(account, request.Password))
        {
            await _users.AccessFailedAsync(account);
            return InvalidCredentials();
        }

        // A concurrent account update must not lead to issuing a token from stale login state.
        if (!(await _users.ResetAccessFailedCountAsync(account)).Succeeded)
            return InvalidCredentials();

        var current = await _accounts.GetByIdAsync(account.Id, cancellationToken);
        if (current is null || current.SecurityStamp != account.SecurityStamp ||
            (current.LockoutEnabled && current.LockoutEnd > DateTimeOffset.UtcNow) ||
            current.AccessLevel is null || !AccountTokenValidator.IsKnownAccessLevel(current.AccessLevel.AccessLevelName))
            return InvalidCredentials();

        return new ServiceResult<AuthenticationSession>(true,
            data: await _sessions.CreateAsync(current, cancellationToken));
    }

    private static ServiceResult<AuthenticationSession> InvalidCredentials() =>
        new(false, "Invalid email or password.", errorType: ServiceErrorType.Unauthorized);
}
