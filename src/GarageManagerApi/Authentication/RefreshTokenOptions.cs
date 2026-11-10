namespace GarageManagerApi.Authentication;

public class RefreshTokenOptions
{
    public const string CookieName = "__Secure-GarageManager.Refresh";
    public int SessionDays { get; set; } = 30;
    public SameSiteMode CookieSameSite { get; set; } = SameSiteMode.Strict;
    public string[] AllowedOrigins { get; set; } = new[] { "https://localhost:4200" };

    public static bool IsValidOrigin(string origin) =>
        Uri.TryCreate(origin, UriKind.Absolute, out var uri) &&
        uri.Scheme is "https" or "http" && uri.AbsolutePath == "/" &&
        string.IsNullOrEmpty(uri.Query) && string.IsNullOrEmpty(uri.Fragment) &&
        string.IsNullOrEmpty(uri.UserInfo) && !origin.EndsWith('/') && !origin.Contains('*');
}
