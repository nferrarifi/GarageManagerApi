namespace GarageManagerApi.Models;

public class RefreshSession
{
    public Guid RefreshSessionId { get; set; } = Guid.NewGuid();
    public Guid AccountId { get; set; }
    public string SecurityStamp { get; set; } = string.Empty;
    public DateTimeOffset CreatedAtUtc { get; set; }
    public DateTimeOffset LastUsedAtUtc { get; set; }
    public DateTimeOffset ExpiresAtUtc { get; set; }
    public DateTimeOffset? RevokedAtUtc { get; set; }
}
