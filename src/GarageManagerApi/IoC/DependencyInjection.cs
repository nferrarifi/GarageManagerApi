using GarageManagerApi.Data;
using GarageManagerApi.Repositories;
using GarageManagerApi.Services;
using GarageManagerApi.Models;
using GarageManagerApi.Authentication;
using Microsoft.EntityFrameworkCore;

namespace GarageManagerApi.IoC;

public static class DependencyInjection
{
    public static void AddServices(IServiceCollection services)
    {
        services.AddIdentityCore<Account>(options =>
        {
            options.User.RequireUniqueEmail = true;
            options.Password.RequiredLength = 8;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequireUppercase = false;
            options.Password.RequireDigit = false;
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
        }).AddEntityFrameworkStores<ApplicationDbContext>();
        services.AddSingleton<TimeProvider>(TimeProvider.System);
        services.AddScoped<IAccessTokenService, AccessTokenService>();
        services.AddScoped<IRefreshSessionService, RefreshSessionService>();
        services.AddScoped<CookieRequestGuard>();
        services.AddScoped<IAuthenticationService, AuthenticationService>();
        services.AddScoped<AccountTokenValidator>();
        services.AddScoped<AccountJwtBearerEvents>();
        services.AddScoped<ICarBrandService, CarBrandService>();
        services.AddScoped<ICarModelService, CarModelService>();
        services.AddScoped<ICarService, CarService>();
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<IOrderService, OrderService>();
    }

    public static void AddRepositories(IServiceCollection services)
    {
        services.AddScoped<ICarBrandRepository, CarBrandRepository>();
        services.AddScoped<ICarModelRepository, CarModelRepository>();
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<ICarRepository, CarRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IAccountRepository, AccountRepository>();
        services.AddScoped<IRefreshSessionRepository, RefreshSessionRepository>();
    }

    public static void AddDbContext(IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
    }
}
