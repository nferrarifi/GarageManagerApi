using System.ComponentModel.DataAnnotations;

namespace GarageManagerApi.Contracts.Requests;

public class UpdateOrderRequest : OrderRequest
{
    [Range(1, int.MaxValue)]
    public int OrderStatusId { get; set; }
}
