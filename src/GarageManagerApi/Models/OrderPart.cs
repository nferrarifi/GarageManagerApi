namespace GarageManagerApi.Models;

public class OrderPart
{
    public int OrderPartId { get; set; }
    public int OrderId { get; set; }
    public string Description { get; set; } = string.Empty;
    public int Quantity { get; set; } = 1;
    public decimal UnitCost { get; set; }
    public decimal UnitPrice { get; set; }

    public Order Order { get; set; } = null!;
}
