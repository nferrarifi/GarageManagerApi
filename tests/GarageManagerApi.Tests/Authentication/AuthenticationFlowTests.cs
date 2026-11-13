using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using GarageManagerApi.Authentication;
using GarageManagerApi.Authorization;
using GarageManagerApi.Contracts.Responses;
using GarageManagerApi.Controllers;
using GarageManagerApi.Data;
using GarageManagerApi.IoC;
using GarageManagerApi.Models;
using GarageManagerApi.Repositories;
using GarageManagerApi.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace GarageManagerApi.Tests.Authentication;

public class AuthenticationFlowTests
{
    [Fact]
    public async Task Login_IssuesTokenAndMiddlewareRejectsItImmediatelyAfterPermissionChange()
    {
        var account = TokenTests.CreateAccount();
        var users = CreateUsers();
        users.Setup(manager => manager.FindByEmailAsync(account.Email!)).ReturnsAsync(account);
        users.Setup(manager => manager.IsLockedOutAsync(account)).ReturnsAsync(false);
        users.Setup(manager => manager.CheckPasswordAsync(account, "ValidPassword123!" )).ReturnsAsync(true);
        users.Setup(manager => manager.ResetAccessFailedCountAsync(account)).ReturnsAsync(IdentityResult.Success);
        using var server = CreateServer(account, users.Object);
        using var client = CreateClient(server);

        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/protected")).StatusCode);
        using var login = await client.PostAsJsonAsync("/api/Auth/login",
            new { email = account.Email, password = "ValidPassword123!" });
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        var body = await login.Content.ReadFromJsonAsync<ApiResponse<AccessTokenResponse>>();
        Assert.NotNull(body!.Result);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", body.Result.AccessToken);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/protected")).StatusCode);

        account.AccessLevelId = AccessLevelIds.ReadOnly;
        account.AccessLevel = new AccessLevel { AccessLevelId = 1, AccessLevelName = AccessPolicies.ReadOnly };
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/protected")).StatusCode);

        using var renewed = await client.PostAsJsonAsync("/api/Auth/login",
            new { email = account.Email, password = "ValidPassword123!" });
        var updated = await renewed.Content.ReadFromJsonAsync<ApiResponse<AccessTokenResponse>>();
        Assert.Equal(AccessPolicies.ReadOnly, updated!.Result!.AccessLevel);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", updated.Result.AccessToken);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/protected")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync("/write")).StatusCode);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task BadPasswordOrLockout_Returns401WithoutIssuingToken(bool locked)
    {
        var account = TokenTests.CreateAccount();
        var users = CreateUsers();
        users.Setup(manager => manager.FindByEmailAsync(account.Email!)).ReturnsAsync(account);
        users.Setup(manager => manager.IsLockedOutAsync(account)).ReturnsAsync(locked);
        users.Setup(manager => manager.CheckPasswordAsync(account, It.IsAny<string>())).ReturnsAsync(false);
        users.Setup(manager => manager.AccessFailedAsync(account)).ReturnsAsync(IdentityResult.Success);
        using var server = CreateServer(account, users.Object);
        using var client = CreateClient(server);

        using var login = await client.PostAsJsonAsync("/api/Auth/login",
            new { email = account.Email, password = "WrongPassword123!" });
        Assert.Equal(HttpStatusCode.Unauthorized, login.StatusCode);
        var body = await login.Content.ReadFromJsonAsync<ApiResponse<AccessTokenResponse>>();
        Assert.Null(body!.Result);
        Assert.Equal("Invalid email or password.", body.Message);
        users.Verify(manager => manager.AccessFailedAsync(account), locked ? Times.Never() : Times.Once());
    }

    [Fact]
    public async Task Registration_DoesNotAcceptCallerSuppliedAccountIdOrAccessLevel()
    {
        var users = CreateUsers();
        Account? created = null;
        users.Setup(manager => manager.CreateAsync(It.IsAny<Account>(), "ValidPassword123!"))
            .Callback<Account, string>((account, _) => created = account)
            .ReturnsAsync(IdentityResult.Success);
        using var server = CreateServer(TokenTests.CreateAccount(), users.Object);
        using var client = CreateClient(server);
        var suppliedId = Guid.NewGuid();
        using var result = await client.PostAsJsonAsync("/api/Auth/register", new
        {
            email = "new@example.com", password = "ValidPassword123!",
            accountId = suppliedId, accessLevelId = AccessLevelIds.CanDelete
        });

        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
        Assert.NotNull(created);
        Assert.NotEqual(Guid.Empty, created.Id);
        Assert.NotEqual(suppliedId, created.Id);
        Assert.Equal(AccessLevelIds.ReadOnly, created.AccessLevelId);
        var response = await result.Content.ReadAsStringAsync();
        Assert.DoesNotContain("ValidPassword123!", response);
        Assert.DoesNotContain("passwordHash", response);
    }

    [Fact]
    public void MissingSigningKey_FailsConfigurationValidation()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddApiAuthentication(new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Jwt:Issuer"] = "issuer", ["Jwt:Audience"] = "audience"
        }).Build());
        using var provider = services.BuildServiceProvider();
        Assert.Throws<OptionsValidationException>(() => provider.GetRequiredService<IOptions<JwtOptions>>().Value);
    }

    internal static HttpClient CreateClient(TestServer server)
    {
        var client = server.CreateClient();
        client.BaseAddress = new Uri("https://localhost");
        client.DefaultRequestHeaders.Add(CookieRequestGuard.HeaderName, "1");
        return client;
    }

    internal static Mock<UserManager<Account>> CreateUsers() => new(
        Mock.Of<IUserStore<Account>>(), Options.Create(new IdentityOptions()),
        new PasswordHasher<Account>(), Array.Empty<IUserValidator<Account>>(),
        Array.Empty<IPasswordValidator<Account>>(), new UpperInvariantLookupNormalizer(),
        new IdentityErrorDescriber(), Mock.Of<IServiceProvider>(), NullLogger<UserManager<Account>>.Instance);

    internal static TestServer CreateServer(Account account, UserManager<Account> users)
    {
        var jwt = TokenTests.CreateOptions();
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Jwt:Issuer"] = jwt.Issuer, ["Jwt:Audience"] = jwt.Audience,
            ["Jwt:SigningKey"] = jwt.SigningKey
        }).Build();
        var repository = new Mock<IAccountRepository>();
        repository.Setup(repo => repo.GetByIdAsync(account.Id, It.IsAny<CancellationToken>())).ReturnsAsync(account);
        return new TestServer(new WebHostBuilder().ConfigureServices(services =>
        {
            services.AddLogging();
            services.AddRouting();
            services.AddControllers().AddApplicationPart(typeof(AuthController).Assembly).AddApiResponseBehavior();
            services.AddApiAuthentication(configuration);
            services.AddSingleton<TimeProvider>(TimeProvider.System);
            services.AddSingleton(repository.Object);
            services.AddSingleton(users);
            services.AddSingleton<SqliteConnection>(_ =>
            {
                var connection = new SqliteConnection("Data Source=:memory:");
                connection.Open();
                connection.CreateFunction("LEN", (string value) => value.TrimEnd().Length);
                return connection;
            });
            services.AddDbContext<ApplicationDbContext>((provider, options) =>
                options.UseSqlite(provider.GetRequiredService<SqliteConnection>()));
            services.AddScoped<IRefreshSessionRepository, RefreshSessionRepository>();
            services.AddScoped<ICustomerRepository, CustomerRepository>();
            services.AddScoped<ICustomerService, CustomerService>();
            services.AddScoped<ICarBrandRepository, CarBrandRepository>();
            services.AddScoped<ICarBrandService, CarBrandService>();
            services.AddScoped<ICarModelRepository, CarModelRepository>();
            services.AddScoped<ICarModelService, CarModelService>();
            services.AddScoped<IRefreshSessionService, RefreshSessionService>();
            services.AddScoped<CookieRequestGuard>();
            services.AddScoped<AccountTokenValidator>();
            services.AddScoped<AccountJwtBearerEvents>();
            services.AddScoped<IAccessTokenService, AccessTokenService>();
            services.AddScoped<GarageManagerApi.Services.IAuthenticationService, AuthenticationService>();
        }).Configure(app =>
        {
            using (var scope = app.ApplicationServices.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                context.Database.EnsureCreated();
                context.Accounts.Add(new Account
                {
                    Id = account.Id, Email = account.Email, NormalizedEmail = account.Email!.ToUpperInvariant(),
                    SecurityStamp = account.SecurityStamp, AccessLevelId = account.AccessLevelId
                });
                context.SaveChanges();
            }
            app.UseApiStatusCodeResponses();
            app.UseRouting();
            app.UseCors("BrowserClient");
            app.UseRateLimiter();
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
                endpoints.MapGet("/protected", () => "ok").RequireAuthorization(AccessPolicies.ReadOnly);
                endpoints.MapGet("/write", () => "ok").RequireAuthorization(AccessPolicies.CanWrite);
            });
        }));
    }
}

