using System.ComponentModel.DataAnnotations;

namespace GarageManagerApi.Contracts.Requests;

public class CatalogQueryRequest : PagedQueryRequest
{
    [Range(0, 100)]
    public override int PageSize { get; set; } = 20;
}
