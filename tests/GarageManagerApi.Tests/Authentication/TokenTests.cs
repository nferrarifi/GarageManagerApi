using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using GarageManagerApi.Authentication;
using GarageManagerApi.Authorization;
using GarageManagerApi.Models;
using GarageManagerApi.Repositories;
using GarageManagerApi.Services;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Moq;

namespace GarageManagerApi.Tests.Authentication;

public class TokenTests
{
    internal static JwtOptions CreateOptions() => new()
    {
        Issuer = "TestIssuer",
        Audience = "TestAudience",
        SigningKey = Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(64)),
        AccessTokenMinutes = 15
    };

    internal static Account CreateAccount() => new()
    {
        Email = "test@example.com",
        SecurityStamp = Guid.NewGuid().ToString(),
        AccessLevelId = AccessLevelIds.CanWrite,
        AccessLevel = new AccessLevel
        {
            AccessLevelId = AccessLevelIds.CanWrite,
            AccessLevelName = AccessPolicies.CanWrite
        }
    };

    [Fact]
    public void IssuedToken_HasValidSignatureAccountAndPermissionClaimsAndUniqueId()
    {
        var options = CreateOptions();
        var account = CreateAccount();
        var service = new AccessTokenService(Options.Create(options), TimeProvider.System);
        var first = service.Issue(account, Guid.NewGuid());
        var second = service.Issue(account, Guid.NewGuid());
        var handler = new JwtSecurityTokenHandler { MapInboundClaims = false };

        var principal = handler.ValidateToken(first.AccessToken, options.CreateValidationParameters(), out var token);

        Assert.Equal(account.Id.ToString(), principal.FindFirst("sub")!.Value);
        Assert.Equal(AccessPolicies.CanWrite, principal.FindFirst(AccessPolicies.ClaimType)!.Value);
        Assert.Equal(account.SecurityStamp, principal.FindFirst(AccountTokenValidator.StampClaim)!.Value);
        Assert.Equal(SecurityAlgorithms.HmacSha256, ((JwtSecurityToken)token).Header.Alg);
        Assert.InRange(first.ExpiresAtUtc, DateTimeOffset.UtcNow.AddMinutes(14), DateTimeOffset.UtcNow.AddMinutes(16));
        Assert.NotEqual(handler.ReadJwtToken(first.AccessToken).Id, handler.ReadJwtToken(second.AccessToken).Id);
    }

    [Theory]
    [InlineData("issuer")]
    [InlineData("audience")]
    [InlineData("key")]
    [InlineData("expired")]
    [InlineData("algorithm")]
    public void Validation_RejectsInvalidToken(string failure)
    {
        var options = CreateOptions();
        var service = new AccessTokenService(Options.Create(options), TimeProvider.System);
        var encoded = service.Issue(CreateAccount(), Guid.NewGuid()).AccessToken;
        if (failure is "expired" or "algorithm")
        {
            var now = DateTime.UtcNow;
            encoded = new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(
                options.Issuer, options.Audience,
                notBefore: now.AddHours(-1),
                expires: failure == "expired" ? now.AddMinutes(-1) : now.AddMinutes(15),
                signingCredentials: new SigningCredentials(
                    new SymmetricSecurityKey(Convert.FromBase64String(options.SigningKey)),
                    failure == "algorithm" ? SecurityAlgorithms.HmacSha384 : SecurityAlgorithms.HmacSha256)));
        }
        if (failure == "issuer") options.Issuer = "OtherIssuer";
        if (failure == "audience") options.Audience = "OtherAudience";
        if (failure == "key") options.SigningKey = CreateOptions().SigningKey;

        Assert.ThrowsAny<SecurityTokenException>(() => new JwtSecurityTokenHandler()
            .ValidateToken(encoded, options.CreateValidationParameters(), out _));
    }

    [Theory]
    [InlineData("unchanged", true)]
    [InlineData("downgraded", false)]
    [InlineData("upgraded", false)]
    [InlineData("deleted", false)]
    [InlineData("stamp", false)]
    [InlineData("locked", false)]
    public async Task AccountValidation_RejectsStalePermissionsOrRevokedAccountState(string change, bool expected)
    {
        var account = CreateAccount();
        var session = new RefreshSession
        {
            AccountId = account.Id, SecurityStamp = account.SecurityStamp!,
            ExpiresAtUtc = DateTimeOffset.UtcNow.AddDays(7)
        };
        var principal = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim("sub", account.Id.ToString()),
            new Claim("sid", session.RefreshSessionId.ToString()),
            new Claim(AccessPolicies.ClaimType, AccessPolicies.CanWrite),
            new Claim(AccountTokenValidator.StampClaim, account.SecurityStamp!)
        }, "Bearer"));
        if (change == "downgraded") account.AccessLevel.AccessLevelName = AccessPolicies.ReadOnly;
        if (change == "upgraded") account.AccessLevel.AccessLevelName = AccessPolicies.CanDelete;
        if (change == "stamp") account.SecurityStamp = "changed";
        if (change == "locked")
        {
            account.LockoutEnabled = true;
            account.LockoutEnd = DateTimeOffset.UtcNow.AddMinutes(15);
        }
        var repository = new Mock<IAccountRepository>();
        repository.Setup(repo => repo.GetByIdAsync(account.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(change == "deleted" ? null : account);
        var sessions = new Mock<IRefreshSessionRepository>();
        sessions.Setup(repo => repo.GetByIdAsync(session.RefreshSessionId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(session);

        Assert.Equal(expected, await new AccountTokenValidator(repository.Object, sessions.Object, TimeProvider.System)
            .ValidateAsync(principal, CancellationToken.None));
    }

    [Fact]
    public async Task AccountValidation_RejectsDevelopmentTokenWithoutAccountIdentity()
    {
        var repository = new Mock<IAccountRepository>(MockBehavior.Strict);
        var principal = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim("sub", "developer"), new Claim(AccessPolicies.ClaimType, AccessPolicies.CanDelete)
        }, "Bearer"));
        Assert.False(await new AccountTokenValidator(repository.Object, Mock.Of<IRefreshSessionRepository>(), TimeProvider.System)
            .ValidateAsync(principal, CancellationToken.None));
        repository.VerifyNoOtherCalls();
    }
}
