using GarageManagerApi.Contracts.Requests;
using GarageManagerApi.Contracts.Responses;
using GarageManagerApi.Services;
using GarageManagerApi.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;

namespace GarageManagerApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[AllowAnonymous]
[EnableRateLimiting("authentication")]
public class AuthController : BaseApiController
{
    private readonly IAuthenticationService _service;
    private readonly IRefreshSessionService _sessions;
    private readonly CookieRequestGuard _guard;
    private readonly RefreshTokenOptions _options;

    public AuthController(IAuthenticationService service, IRefreshSessionService sessions,
        CookieRequestGuard guard, IOptions<RefreshTokenOptions> options)
    {
        _service = service;
        _sessions = sessions;
        _guard = guard;
        _options = options.Value;
    }

    [HttpPost("register")]
    [ProducesResponseType(typeof(ApiResponse<AccountResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult> Register(RegisterRequest request, CancellationToken cancellationToken)
    {
        Response.Headers.CacheControl = "no-store";
        return HandleServiceResult(await _service.RegisterAsync(request, cancellationToken));
    }

    [HttpPost("login")]
    [ProducesResponseType(typeof(ApiResponse<AccessTokenResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> Login(LoginRequest request,
        [FromHeader(Name = CookieRequestGuard.HeaderName)] string? csrfProtection,
        CancellationToken cancellationToken)
    {
        Response.Headers.CacheControl = "no-store";
        if (!_guard.IsAllowed(Request, csrfProtection)) return InvalidCookieRequest();
        return HandleSessionResult(await _service.LoginAsync(request, cancellationToken));
    }

    [HttpPost("refresh")]
    [ProducesResponseType(typeof(ApiResponse<AccessTokenResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult> Refresh(
        [FromHeader(Name = CookieRequestGuard.HeaderName)] string? csrfProtection,
        CancellationToken cancellationToken)
    {
        Response.Headers.CacheControl = "no-store";
        if (!_guard.IsAllowed(Request, csrfProtection)) return InvalidCookieRequest();
        var result = await _sessions.RefreshAsync(Request.Cookies[RefreshTokenOptions.CookieName], cancellationToken);
        if (!result.Success) ClearRefreshCookie();
        return HandleSessionResult(result);
    }

    [HttpPost("logout")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult> Logout(
        [FromHeader(Name = CookieRequestGuard.HeaderName)] string? csrfProtection,
        CancellationToken cancellationToken)
    {
        Response.Headers.CacheControl = "no-store";
        if (!_guard.IsAllowed(Request, csrfProtection)) return InvalidCookieRequest();
        await _sessions.LogoutAsync(Request.Cookies[RefreshTokenOptions.CookieName], cancellationToken);
        ClearRefreshCookie();
        return NoContent();
    }

    private ActionResult HandleSessionResult(ServiceResult<AuthenticationSession> result)
    {
        if (!result.Success) return HandleServiceResult(result);
        var session = result.Data!;
        var cookie = CookieOptions();
        cookie.Expires = session.RefreshExpiresAtUtc;
        Response.Cookies.Append(RefreshTokenOptions.CookieName, session.RefreshToken, cookie);
        return HandleServiceResult(new ServiceResult<AccessTokenResponse>(true, data: session.AccessToken));
    }

    private CookieOptions CookieOptions() => new()
    {
        HttpOnly = true, Secure = true, SameSite = _options.CookieSameSite,
        Path = $"{Request.PathBase}/api/Auth", IsEssential = true
    };

    private void ClearRefreshCookie() => Response.Cookies.Delete(RefreshTokenOptions.CookieName, CookieOptions());
    private ActionResult InvalidCookieRequest() => StatusCode(403,
        ApiResponse<object>.Fail(403, "Use HTTPS, a trusted origin, and X-CSRF-Protection: 1."));
}
