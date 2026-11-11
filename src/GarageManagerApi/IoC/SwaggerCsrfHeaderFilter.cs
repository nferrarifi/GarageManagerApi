using GarageManagerApi.Authentication;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace GarageManagerApi.IoC;

public sealed class SwaggerCsrfHeaderFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var header = operation.Parameters?.FirstOrDefault(parameter =>
            parameter.In == ParameterLocation.Header &&
            string.Equals(parameter.Name, CookieRequestGuard.HeaderName, StringComparison.OrdinalIgnoreCase));

        if (header?.Schema is not null)
        {
            header.Schema.Default = new OpenApiString("1");
        }
    }
}
