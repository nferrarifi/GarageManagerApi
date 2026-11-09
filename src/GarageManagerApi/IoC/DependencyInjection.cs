using GarageManagerApi.Data;
using GarageManagerApi.Repositories;
using GarageManagerApi.Services;
using Microsoft.EntityFrameworkCore;

namespace GarageManagerApi.IoC;

public static class DependencyInjection
{
    public static void AddServices(IServiceCollection services)
    {
        services.AddScoped<ICarBrandService, CarBrandService>();
        services.AddScoped<ICarModelService, CarModelService>();
    }

    public static void AddRepositories(IServiceCollection services)
    {
        services.AddScoped<ICarBrandRepository, CarBrandRepository>();
        services.AddScoped<ICarModelRepository, CarModelRepository>();
    }

    public static void AddDbContext(IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
    }
}
