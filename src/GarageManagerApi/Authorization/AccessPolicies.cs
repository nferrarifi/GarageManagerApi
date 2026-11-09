namespace GarageManagerApi.Authorization;

public static class AccessPolicies
{
    public const string ClaimType = "access_level";
    public const string ReadOnly = "ReadOnly";
    public const string CanWrite = "CanWrite";
    public const string CanDelete = "CanDelete";
}
