using System.Security.Cryptography;
using System.Text;
using GarageManagerApi.Authentication;
using GarageManagerApi.Models;
using GarageManagerApi.Repositories;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;

namespace GarageManagerApi.Services;

public class RefreshSessionService : IRefreshSessionService
{
    private readonly IRefreshSessionRepository _sessions;
    private readonly IAccountRepository _accounts;
    private readonly IAccessTokenService _tokens;
    private readonly RefreshTokenOptions _options;
    private readonly TimeProvider _time;

    public RefreshSessionService(IRefreshSessionRepository sessions, IAccountRepository accounts,
        IAccessTokenService tokens, IOptions<RefreshTokenOptions> options, TimeProvider time)
    {
        _sessions = sessions;
        _accounts = accounts;
        _tokens = tokens;
        _options = options.Value;
        _time = time;
    }

    public async Task<AuthenticationSession> CreateAsync(Account account, CancellationToken cancellationToken)
    {
        var now = _time.GetUtcNow();
        var session = new RefreshSession
        {
            AccountId = account.Id, SecurityStamp = account.SecurityStamp!,
            CreatedAtUtc = now, LastUsedAtUtc = now, ExpiresAtUtc = now.AddDays(_options.SessionDays)
        };
        var rawToken = NewToken();
        var accessToken = _tokens.Issue(account, session.RefreshSessionId);
        await _sessions.CreateAsync(session, new RefreshToken
        {
            RefreshSessionId = session.RefreshSessionId, TokenHash = HashToken(rawToken), CreatedAtUtc = now
        }, cancellationToken);
        return new AuthenticationSession(accessToken, rawToken, session.ExpiresAtUtc);
    }

    public async Task<ServiceResult<AuthenticationSession>> RefreshAsync(string? token, CancellationToken cancellationToken)
    {
        if (!IsValidTokenFormat(token)) return InvalidRefresh();
        var now = _time.GetUtcNow();
        var replacement = NewToken();
        var session = await _sessions.RotateAsync(HashToken(token!), new RefreshToken
        {
            TokenHash = HashToken(replacement), CreatedAtUtc = now
        }, now, cancellationToken);
        if (session is null) return InvalidRefresh();

        var account = await _accounts.GetByIdAsync(session.AccountId, cancellationToken);
        if (account is null || account.TwoFactorEnabled ||
            (account.LockoutEnabled && account.LockoutEnd > now) ||
            string.IsNullOrEmpty(account.SecurityStamp) || account.SecurityStamp != session.SecurityStamp ||
            account.AccessLevel is null || !AccountTokenValidator.IsKnownAccessLevel(account.AccessLevel.AccessLevelName))
        {
            await _sessions.RevokeAsync(HashToken(token!), now, cancellationToken);
            return InvalidRefresh();
        }

        return new ServiceResult<AuthenticationSession>(true, data: new AuthenticationSession(
            _tokens.Issue(account, session.RefreshSessionId), replacement, session.ExpiresAtUtc));
    }

    public async Task LogoutAsync(string? token, CancellationToken cancellationToken)
    {
        if (IsValidTokenFormat(token))
            await _sessions.RevokeAsync(HashToken(token!), _time.GetUtcNow(), cancellationToken);
    }

    public static string HashToken(string token) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
    private static string NewToken() => WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(64));
    private static bool IsValidTokenFormat(string? token) => token is { Length: 86 } &&
        token.All(character => char.IsAsciiLetterOrDigit(character) || character is '-' or '_');
    private static ServiceResult<AuthenticationSession> InvalidRefresh() =>
        new(false, "Invalid or expired session. Log in again.", errorType: ServiceErrorType.Unauthorized);
}
