using GarageManagerApi.Contracts.Responses;

namespace GarageManagerApi.Services;

// Internal service result: controllers send RefreshToken only in an HttpOnly cookie, never JSON.
public sealed record AuthenticationSession(AccessTokenResponse AccessToken, string RefreshToken,
    DateTimeOffset RefreshExpiresAtUtc);
