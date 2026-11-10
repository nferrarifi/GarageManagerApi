using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using GarageManagerApi.Authorization;
using GarageManagerApi.Authentication;
using GarageManagerApi.Contracts.Responses;
using Microsoft.Extensions.Options;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Cors.Infrastructure;

namespace GarageManagerApi.IoC;

public static class AuthenticationConfiguration
{
    public static IServiceCollection AddApiAuthentication(this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddOptions<RefreshTokenOptions>()
            .Bind(configuration.GetSection("RefreshTokens"))
            .Validate(options => options.SessionDays is >= 1 and <= 30, "RefreshTokens:SessionDays must be 1-30.")
            .Validate(options => options.CookieSameSite is SameSiteMode.Strict or SameSiteMode.Lax or SameSiteMode.None,
                "RefreshTokens:CookieSameSite must be Strict, Lax, or None.")
            .Validate(options => options.AllowedOrigins is not null &&
                options.AllowedOrigins.All(RefreshTokenOptions.IsValidOrigin),
                "RefreshTokens:AllowedOrigins must contain explicit HTTP(S) origins without paths or wildcards.")
            .ValidateOnStart();
        services.AddCors();
        services.AddOptions<CorsOptions>().Configure<IOptions<RefreshTokenOptions>>((cors, refresh) =>
            cors.AddPolicy("BrowserClient", builder =>
            {
                builder.WithOrigins(refresh.Value.AllowedOrigins).AllowAnyMethod().AllowAnyHeader().AllowCredentials();
            }));

        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .Validate(options => !string.IsNullOrWhiteSpace(options.Issuer), "Jwt:Issuer is required.")
            .Validate(options => !string.IsNullOrWhiteSpace(options.Audience), "Jwt:Audience is required.")
            .Validate(options => options.HasValidSigningKey(),
                "Jwt:SigningKey must be a Base64-encoded secret containing at least 32 random bytes.")
            .Validate(options => options.AccessTokenMinutes is >= 1 and <= 60,
                "Jwt:AccessTokenMinutes must be between 1 and 60.")
            .ValidateOnStart();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtOptions>>((options, jwt) =>
            {
                options.MapInboundClaims = false;
                options.IncludeErrorDetails = false;
                options.SaveToken = false;
                options.Authority = string.Empty;
                options.MetadataAddress = string.Empty;
                options.TokenValidationParameters = jwt.Value.CreateValidationParameters();
                options.EventsType = typeof(AccountJwtBearerEvents);
            });

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddPolicy("authentication", context => RateLimitPartition.GetFixedWindowLimiter(
                context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = 10,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = 0,
                    AutoReplenishment = true
                }));
            options.OnRejected = async (context, cancellationToken) =>
                await context.HttpContext.Response.WriteAsJsonAsync(
                    ApiResponse<object>.Fail(429, "Too many authentication attempts. Try again later."),
                    cancellationToken);
        });

        services.AddAuthorization(options =>
        {
            options.FallbackPolicy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build();

            options.AddPolicy(AccessPolicies.ReadOnly, policy => policy
                .RequireAuthenticatedUser()
                .RequireClaim(AccessPolicies.ClaimType,
                    AccessPolicies.ReadOnly, AccessPolicies.CanWrite, AccessPolicies.CanDelete));

            options.AddPolicy(AccessPolicies.CanWrite, policy => policy
                .RequireAuthenticatedUser()
                .RequireClaim(AccessPolicies.ClaimType,
                    AccessPolicies.CanWrite, AccessPolicies.CanDelete));

            options.AddPolicy(AccessPolicies.CanDelete, policy => policy
                .RequireAuthenticatedUser()
                .RequireClaim(AccessPolicies.ClaimType, AccessPolicies.CanDelete));
        });

        return services;
    }
}
