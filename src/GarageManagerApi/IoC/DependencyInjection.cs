using GarageManagerApi.Data;
using Microsoft.EntityFrameworkCore;

namespace GarageManagerApi.IoC;

public static class DependencyInjection
{
    public static void AddDbContext(IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
    }
}
