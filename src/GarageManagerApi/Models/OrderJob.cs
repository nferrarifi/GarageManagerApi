namespace GarageManagerApi.Models;

public class OrderJob
{
    public int OrderJobId { get; set; }
    public int OrderId { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Cost { get; set; }
    public decimal Price { get; set; }

    public Order Order { get; set; } = null!;
}
