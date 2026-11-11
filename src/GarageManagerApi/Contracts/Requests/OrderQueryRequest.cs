using System.ComponentModel.DataAnnotations;

namespace GarageManagerApi.Contracts.Requests;

public class OrderQueryRequest : PagedQueryRequest
{
    [Range(1, int.MaxValue)]
    public int? CustomerId { get; set; }

    [Range(1, int.MaxValue)]
    public int? CarId { get; set; }

    [Range(1, int.MaxValue)]
    public int? OrderStatusId { get; set; }
}
