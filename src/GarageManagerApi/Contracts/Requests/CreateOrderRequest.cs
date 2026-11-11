using System.ComponentModel.DataAnnotations;

namespace GarageManagerApi.Contracts.Requests;

public class CreateOrderRequest : OrderRequest
{
    [Range(1, int.MaxValue)]
    public int CustomerId { get; set; }

    [Range(1, int.MaxValue)]
    public int CarId { get; set; }
}
