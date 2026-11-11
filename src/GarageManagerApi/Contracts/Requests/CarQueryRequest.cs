using System.ComponentModel.DataAnnotations;

namespace GarageManagerApi.Contracts.Requests;

public class CarQueryRequest : PagedQueryRequest
{
    [Range(1, int.MaxValue)]
    public int? CustomerId { get; set; }

    [Range(1, int.MaxValue)]
    public int? CarModelId { get; set; }

    [Range(1, int.MaxValue)]
    public int? CarBrandId { get; set; }
}
