namespace GarageManagerApi.Contracts.Responses;

public sealed record AccessTokenResponse(string AccessToken, DateTimeOffset ExpiresAtUtc,
    Guid AccountId, string AccessLevel, string TokenType = "Bearer");
