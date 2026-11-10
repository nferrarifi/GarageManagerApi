using Microsoft.Extensions.Options;

namespace GarageManagerApi.Authentication;

public class CookieRequestGuard
{
    public const string HeaderName = "X-CSRF-Protection";
    private readonly RefreshTokenOptions _options;
    public CookieRequestGuard(IOptions<RefreshTokenOptions> options) => _options = options.Value;

    public bool IsAllowed(HttpRequest request, string? headerValue)
    {
        if (!request.IsHttps || headerValue != "1") return false;
        if (!request.Headers.TryGetValue("Origin", out var origins)) return true; // Non-browser clients.
        if (origins.Count != 1 || !RefreshTokenOptions.IsValidOrigin(origins[0]!)) return false;
        var origin = origins[0]!;
        return string.Equals(origin, $"{request.Scheme}://{request.Host}", StringComparison.OrdinalIgnoreCase) ||
            _options.AllowedOrigins.Contains(origin, StringComparer.OrdinalIgnoreCase);
    }
}
