using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using GarageManagerApi.Authentication;
using GarageManagerApi.Authorization;
using GarageManagerApi.Contracts.Responses;
using GarageManagerApi.Data;
using GarageManagerApi.Models;
using GarageManagerApi.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Moq;

namespace GarageManagerApi.Tests.Authentication;

public class RefreshFlowTests
{
    [Fact]
    public async Task Login_StoresOnlyHashAndSetsSecureCookieWithoutLeakingRefreshTokenIntoJson()
    {
        var account = TokenTests.CreateAccount();
        using var server = Server(account);
        using var client = AuthenticationFlowTests.CreateClient(server);
        using var response = await Login(client, account);
        var cookie = response.Headers.GetValues("Set-Cookie").Single();
        var raw = CookiePair(response).Split('=')[1];
        var json = await response.Content.ReadAsStringAsync();

        Assert.Contains("httponly", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("secure", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("samesite=strict", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("path=/api/Auth", cookie);
        Assert.DoesNotContain(raw, json);
        Assert.DoesNotContain("refreshToken", json);
        using var scope = server.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var stored = await context.RefreshTokens.AsNoTracking().SingleAsync();
        Assert.Equal(RefreshSessionService.HashToken(raw), stored.TokenHash);
        Assert.NotEqual(raw, stored.TokenHash);
        var session = await context.RefreshSessions.AsNoTracking().SingleAsync();
        Assert.Equal(account.Id, session.AccountId);
        Assert.InRange(session.ExpiresAtUtc - session.CreatedAtUtc, TimeSpan.FromDays(29.99), TimeSpan.FromDays(30.01));
    }

    [Fact]
    public async Task ExpiredAccessToken_CanRefreshWithCurrentPermissions_AndReplayRevokesWholeSession()
    {
        var account = TokenTests.CreateAccount();
        using var server = Server(account);
        using var client = AuthenticationFlowTests.CreateClient(server);
        using var login = await Login(client, account);
        var originalCookie = CookiePair(login);
        var original = (await login.Content.ReadFromJsonAsync<ApiResponse<AccessTokenResponse>>())!.Result!;
        var options = server.Services.GetRequiredService<IOptions<JwtOptions>>().Value;
        var oldClaims = new JwtSecurityTokenHandler().ReadJwtToken(original.AccessToken).Claims;
        var expired = new JwtSecurityToken(options.Issuer, options.Audience, oldClaims,
            DateTime.UtcNow.AddHours(-1), DateTime.UtcNow.AddMinutes(-1),
            new SigningCredentials(new SymmetricSecurityKey(Convert.FromBase64String(options.SigningKey)),
                SecurityAlgorithms.HmacSha256));
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer",
            new JwtSecurityTokenHandler().WriteToken(expired));
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/protected")).StatusCode);

        account.AccessLevelId = AccessLevelIds.ReadOnly;
        account.AccessLevel = new AccessLevel { AccessLevelId = 1, AccessLevelName = AccessPolicies.ReadOnly };
        SetCookie(client, originalCookie);
        using var refresh = await client.PostAsync("/api/Auth/refresh", null);
        Assert.Equal(HttpStatusCode.OK, refresh.StatusCode);
        var replacementCookie = CookiePair(refresh);
        Assert.NotEqual(originalCookie, replacementCookie);
        var token = (await refresh.Content.ReadFromJsonAsync<ApiResponse<AccessTokenResponse>>())!.Result!;
        Assert.Equal(AccessPolicies.ReadOnly, token.AccessLevel);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.AccessToken);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/protected")).StatusCode);

        // Reusing the original consumed token compromises this session's whole family.
        SetCookie(client, originalCookie);
        using var replay = await client.PostAsync("/api/Auth/refresh", null);
        Assert.Equal(HttpStatusCode.Unauthorized, replay.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/protected")).StatusCode);
        SetCookie(client, replacementCookie);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostAsync("/api/Auth/refresh", null)).StatusCode);
    }

    [Fact]
    public async Task Logout_RevokesCurrentSessionAndAccessTokenButPreservesAnotherLogin()
    {
        var account = TokenTests.CreateAccount();
        using var server = Server(account);
        using var client = AuthenticationFlowTests.CreateClient(server);
        using var first = await Login(client, account);
        using var second = await Login(client, account);
        var firstToken = (await first.Content.ReadFromJsonAsync<ApiResponse<AccessTokenResponse>>())!.Result!;
        var secondToken = (await second.Content.ReadFromJsonAsync<ApiResponse<AccessTokenResponse>>())!.Result!;
        SetCookie(client, CookiePair(first));
        using var logout = await client.PostAsync("/api/Auth/logout", null);
        Assert.Equal(HttpStatusCode.NoContent, logout.StatusCode);
        Assert.Contains("expires=", logout.Headers.GetValues("Set-Cookie").Single());
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", firstToken.AccessToken);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/protected")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostAsync("/api/Auth/refresh", null)).StatusCode);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", secondToken.AccessToken);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/protected")).StatusCode);
    }

    [Theory]
    [InlineData("expired")]
    [InlineData("stamp")]
    [InlineData("locked")]
    [InlineData("deleted")]
    public async Task InvalidSessionOrAccount_CannotRefresh(string failure)
    {
        var account = TokenTests.CreateAccount();
        using var server = Server(account);
        using var client = AuthenticationFlowTests.CreateClient(server);
        using var login = await Login(client, account);
        SetCookie(client, CookiePair(login));
        if (failure == "stamp") account.SecurityStamp = "changed";
        if (failure == "locked")
        {
            account.LockoutEnabled = true;
            account.LockoutEnd = DateTimeOffset.UtcNow.AddMinutes(15);
        }
        if (failure == "deleted")
        {
            using var scope = server.Services.CreateScope();
            await scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Accounts.ExecuteDeleteAsync();
        }
        if (failure == "expired")
        {
            using var scope = server.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var expiredAt = DateTimeOffset.UtcNow.AddMinutes(-1);
            await context.RefreshSessions.ExecuteUpdateAsync(update =>
                update.SetProperty(session => session.ExpiresAtUtc, expiredAt));
        }
        using var refresh = await client.PostAsync("/api/Auth/refresh", null);
        Assert.Equal(HttpStatusCode.Unauthorized, refresh.StatusCode);
    }

    [Theory]
    [InlineData("header")]
    [InlineData("origin")]
    [InlineData("http")]
    public async Task CookieEndpoints_RejectCsrfAttemptsWithoutRotatingSession(string failure)
    {
        var account = TokenTests.CreateAccount();
        using var server = Server(account);
        using var client = AuthenticationFlowTests.CreateClient(server);
        using var login = await Login(client, account);
        SetCookie(client, CookiePair(login));
        if (failure == "header") client.DefaultRequestHeaders.Remove(CookieRequestGuard.HeaderName);
        if (failure == "origin") client.DefaultRequestHeaders.Add("Origin", "https://untrusted.example");
        var prefix = failure == "http" ? "http://localhost" : "https://localhost";
        Assert.Equal(HttpStatusCode.Forbidden, (await client.PostAsync(prefix + "/api/Auth/refresh", null)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.PostAsync(prefix + "/api/Auth/logout", null)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.PostAsJsonAsync(prefix + "/api/Auth/login",
            new { email = account.Email, password = "ValidPassword123!" })).StatusCode);
        using var scope = server.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        Assert.Equal(1, await context.RefreshTokens.CountAsync());
        Assert.Null((await context.RefreshSessions.AsNoTracking().SingleAsync()).RevokedAtUtc);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("not-a-token")]
    [InlineData("AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA")]
    public async Task MissingMalformedOrUnknownRefresh_Returns401(string? raw)
    {
        using var server = Server(TokenTests.CreateAccount());
        using var client = AuthenticationFlowTests.CreateClient(server);
        if (raw is not null) SetCookie(client, $"{RefreshTokenOptions.CookieName}={raw}");
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostAsync("/api/Auth/refresh", null)).StatusCode);
    }

    [Fact]
    public async Task FailedRotation_RollsBackConsumptionSoOriginalTokenStillWorks()
    {
        var account = TokenTests.CreateAccount();
        using var server = Server(account);
        using var client = AuthenticationFlowTests.CreateClient(server);
        using var login = await Login(client, account);
        var cookie = CookiePair(login);
        var hash = RefreshSessionService.HashToken(cookie.Split('=')[1]);
        using (var scope = server.Services.CreateScope())
        {
            var repository = scope.ServiceProvider.GetRequiredService<GarageManagerApi.Repositories.IRefreshSessionRepository>();
            await Assert.ThrowsAsync<DbUpdateException>(() => repository.RotateAsync(hash,
                new RefreshToken { TokenHash = hash, CreatedAtUtc = DateTimeOffset.UtcNow },
                DateTimeOffset.UtcNow, CancellationToken.None));
        }
        SetCookie(client, cookie);
        Assert.Equal(HttpStatusCode.OK, (await client.PostAsync("/api/Auth/refresh", null)).StatusCode);
    }

    [Fact]
    public async Task AllowedBrowserOrigin_CanRefreshWithCredentials()
    {
        using var server = Server(TokenTests.CreateAccount());
        using var client = AuthenticationFlowTests.CreateClient(server);
        using var preflight = new HttpRequestMessage(HttpMethod.Options, "/api/Auth/refresh");
        preflight.Headers.Add("Origin", "https://localhost:4200");
        preflight.Headers.Add("Access-Control-Request-Method", "POST");
        preflight.Headers.Add("Access-Control-Request-Headers", CookieRequestGuard.HeaderName);
        using var response = await client.SendAsync(preflight);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal("https://localhost:4200", response.Headers.GetValues("Access-Control-Allow-Origin").Single());
        Assert.Equal("true", response.Headers.GetValues("Access-Control-Allow-Credentials").Single());
    }

    private static TestServer Server(Account account)
    {
        var users = AuthenticationFlowTests.CreateUsers();
        users.Setup(manager => manager.FindByEmailAsync(account.Email!)).ReturnsAsync(account);
        users.Setup(manager => manager.IsLockedOutAsync(account)).ReturnsAsync(false);
        users.Setup(manager => manager.CheckPasswordAsync(account, "ValidPassword123!")).ReturnsAsync(true);
        users.Setup(manager => manager.ResetAccessFailedCountAsync(account)).ReturnsAsync(IdentityResult.Success);
        return AuthenticationFlowTests.CreateServer(account, users.Object);
    }

    private static async Task<HttpResponseMessage> Login(HttpClient client, Account account)
    {
        var response = await client.PostAsJsonAsync("/api/Auth/login",
            new { email = account.Email, password = "ValidPassword123!" });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return response;
    }

    private static string CookiePair(HttpResponseMessage response) =>
        response.Headers.GetValues("Set-Cookie").Single(header =>
            header.StartsWith(RefreshTokenOptions.CookieName + "=", StringComparison.Ordinal)).Split(';')[0];

    private static void SetCookie(HttpClient client, string cookie)
    {
        client.DefaultRequestHeaders.Remove("Cookie");
        client.DefaultRequestHeaders.Add("Cookie", cookie);
    }
}
