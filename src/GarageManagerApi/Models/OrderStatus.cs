namespace GarageManagerApi.Models;

public class OrderStatus
{
    public const int OpenId = 1;
    public const int InProgressId = 2;
    public const int CompletedId = 3;
    public const int CancelledId = 4;

    public int OrderStatusId { get; set; }
    public string OrderStatusName { get; set; } = string.Empty;
}
