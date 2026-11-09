using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using GarageManagerApi.Authorization;

namespace GarageManagerApi.IoC;

public static class AuthenticationConfiguration
{
    public static IServiceCollection AddApiAuthentication(this IServiceCollection services,
        IConfiguration configuration, IHostEnvironment environment)
    {
        string? authority = null;
        string? audience = null;
        if (!environment.IsDevelopment())
        {
            authority = configuration["Authentication:Schemes:Bearer:Authority"];
            audience = configuration["Authentication:Schemes:Bearer:Audience"];
            if (!Uri.TryCreate(authority, UriKind.Absolute, out var uri) ||
                uri.Scheme != Uri.UriSchemeHttps || string.IsNullOrWhiteSpace(audience))
            {
                throw new InvalidOperationException(
                    "Outside Development, configure an HTTPS Authentication:Schemes:Bearer:Authority " +
                    "and an Authentication:Schemes:Bearer:Audience for your identity provider.");
            }
        }

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
            {
                options.MapInboundClaims = false;
                options.IncludeErrorDetails = false;
                options.TokenValidationParameters.NameClaimType = "unique_name";
                if (!environment.IsDevelopment())
                {
                    options.Authority = authority;
                    options.Audience = audience;
                }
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
