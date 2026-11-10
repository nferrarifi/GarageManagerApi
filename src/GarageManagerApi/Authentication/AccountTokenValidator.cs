using System.Security.Claims;
using GarageManagerApi.Authorization;
using GarageManagerApi.Repositories;

namespace GarageManagerApi.Authentication;

public class AccountTokenValidator
{
    public const string StampClaim = "security_stamp";
    private readonly IAccountRepository _accounts;
    private readonly IRefreshSessionRepository _sessions;
    private readonly TimeProvider _time;

    public AccountTokenValidator(IAccountRepository accounts, IRefreshSessionRepository sessions, TimeProvider time)
    {
        _accounts = accounts;
        _sessions = sessions;
        _time = time;
    }

    public static bool IsKnownAccessLevel(string? name) =>
        name is AccessPolicies.ReadOnly or AccessPolicies.CanWrite or AccessPolicies.CanDelete;

    public async Task<bool> ValidateAsync(ClaimsPrincipal principal, CancellationToken cancellationToken)
    {
        var subjects = principal.FindAll("sub").ToArray();
        var levels = principal.FindAll(AccessPolicies.ClaimType).ToArray();
        var stamps = principal.FindAll(StampClaim).ToArray();
        var sessions = principal.FindAll("sid").ToArray();
        if (subjects.Length != 1 || levels.Length != 1 || stamps.Length != 1 || sessions.Length != 1 ||
            !Guid.TryParse(sessions[0].Value, out var sessionId) ||
            !Guid.TryParse(subjects[0].Value, out var accountId) ||
            !IsKnownAccessLevel(levels[0].Value) || string.IsNullOrEmpty(stamps[0].Value))
            return false;

        var account = await _accounts.GetByIdAsync(accountId, cancellationToken);
        if (account is null) return false;
        var session = await _sessions.GetByIdAsync(sessionId, cancellationToken);
        return session is not null && session.AccountId == account.Id &&
            session.RevokedAtUtc is null && session.ExpiresAtUtc > _time.GetUtcNow() &&
            session.SecurityStamp == account.SecurityStamp && !account.TwoFactorEnabled &&
            !(account.LockoutEnabled && account.LockoutEnd > _time.GetUtcNow()) &&
            account.AccessLevel is not null &&
            string.Equals(account.AccessLevel.AccessLevelName, levels[0].Value, StringComparison.Ordinal) &&
            string.Equals(account.SecurityStamp, stamps[0].Value, StringComparison.Ordinal);
    }
}
