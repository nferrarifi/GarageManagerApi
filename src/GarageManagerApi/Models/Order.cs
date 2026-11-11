namespace GarageManagerApi.Models;

public class Order
{
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public int CarId { get; set; }
    public int OrderStatusId { get; set; } = OrderStatus.OpenId;
    public decimal OrderTotal { get; set; }
    public DateTimeOffset OpenedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? CompletedAtUtc { get; set; }
    public string? Description { get; set; }

    public Customer Customer { get; set; } = null!;
    public Car Car { get; set; } = null!;
    public OrderStatus OrderStatus { get; set; } = null!;
    public ICollection<OrderJob> Jobs { get; set; } = new List<OrderJob>();
    public ICollection<OrderPart> Parts { get; set; } = new List<OrderPart>();
}
