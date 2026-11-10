using GarageManagerApi.IoC;
using GarageManagerApi.Middleware;
namespace GarageManagerApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);



            // Add services to the container.
            builder.Services.AddControllers().AddApiResponseBehavior();
            builder.Services.AddApiAuthentication(builder.Configuration);
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddApiSwagger();
            DependencyInjection.AddDbContext(builder.Services, builder.Configuration);
            DependencyInjection.AddRepositories(builder.Services);
            DependencyInjection.AddServices(builder.Services);

            var app = builder.Build();


            #region Middleware
            app.UseMiddleware<GlobalExceptionHandler>();
            app.UseApiStatusCodeResponses();
            #endregion

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseCors("BrowserClient");

            app.UseRateLimiter();
            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
