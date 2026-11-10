using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace GarageManagerApi.Authentication;

public class AccountJwtBearerEvents : JwtBearerEvents
{
    private readonly AccountTokenValidator _validator;
    public AccountJwtBearerEvents(AccountTokenValidator validator) => _validator = validator;

    public override async Task TokenValidated(TokenValidatedContext context)
    {
        if (context.Principal is null ||
            !await _validator.ValidateAsync(context.Principal, context.HttpContext.RequestAborted))
            context.Fail("Token no longer matches the account.");
    }
}
