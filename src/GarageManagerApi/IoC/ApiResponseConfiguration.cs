using GarageManagerApi.Contracts.Responses;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;

namespace GarageManagerApi.IoC;

public static class ApiResponseConfiguration
{
    public static IMvcBuilder AddApiResponseBehavior(this IMvcBuilder mvc)
    {
        return mvc.ConfigureApiBehaviorOptions(options =>
        {
            options.SuppressMapClientErrors = true;
            options.InvalidModelStateResponseFactory = context =>
            {
                var errors = context.ModelState.SelectMany(entry => entry.Value!.Errors.Select(error =>
                    $"{entry.Key}: {(string.IsNullOrEmpty(error.ErrorMessage) ? "Invalid value." : error.ErrorMessage)}"));
                return new BadRequestObjectResult(
                    ApiResponse<object>.Fail(400, "Validation failed.", errors));
            };
        });
    }

    public static IApplicationBuilder UseApiStatusCodeResponses(this IApplicationBuilder app)
    {
        return app.UseStatusCodePages(async statusContext =>
        {
            var response = statusContext.HttpContext.Response;
            await response.WriteAsJsonAsync(ApiResponse<object>.Fail(
                response.StatusCode, ReasonPhrases.GetReasonPhrase(response.StatusCode)));
        });
    }
}
