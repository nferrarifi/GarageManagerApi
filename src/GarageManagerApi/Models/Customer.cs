namespace GarageManagerApi.Models;

public class Customer
{
    public int CustomerId { get; set; }
    public Guid AccountId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public bool IsBusiness { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public DateTimeOffset? ArchivedAtUtc { get; set; }

    public Account Account { get; set; } = null!;
    public IEnumerable<Car> Cars { get; set; } = null!;
}
