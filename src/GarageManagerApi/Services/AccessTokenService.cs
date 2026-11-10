using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using GarageManagerApi.Authentication;
using GarageManagerApi.Authorization;
using GarageManagerApi.Contracts.Responses;
using GarageManagerApi.Models;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace GarageManagerApi.Services;

public class AccessTokenService : IAccessTokenService
{
    private readonly JwtOptions _options;
    private readonly TimeProvider _time;

    public AccessTokenService(IOptions<JwtOptions> options, TimeProvider time)
    {
        _options = options.Value;
        _time = time;
    }

    public AccessTokenResponse Issue(Account account, Guid sessionId)
    {
        var accessLevel = account.AccessLevel.AccessLevelName;
        if (sessionId == Guid.Empty || !AccountTokenValidator.IsKnownAccessLevel(accessLevel) || string.IsNullOrEmpty(account.SecurityStamp))
            throw new InvalidOperationException("Account authentication state is invalid.");

        var now = _time.GetUtcNow();
        var expires = now.AddMinutes(_options.AccessTokenMinutes);
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, account.Id.ToString()),
            new Claim("sid", sessionId.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(JwtRegisteredClaimNames.Iat, now.ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64),
            new Claim(AccessPolicies.ClaimType, accessLevel),
            new Claim(AccountTokenValidator.StampClaim, account.SecurityStamp)
        };
        var token = new JwtSecurityToken(_options.Issuer, _options.Audience, claims,
            now.UtcDateTime, expires.UtcDateTime,
            new SigningCredentials(new SymmetricSecurityKey(Convert.FromBase64String(_options.SigningKey)),
                SecurityAlgorithms.HmacSha256));

        return new AccessTokenResponse(new JwtSecurityTokenHandler().WriteToken(token),
            expires, account.Id, accessLevel);
    }
}
