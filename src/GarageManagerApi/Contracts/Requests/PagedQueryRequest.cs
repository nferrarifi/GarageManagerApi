using System.ComponentModel.DataAnnotations;

namespace GarageManagerApi.Contracts.Requests;

public class PagedQueryRequest
{
    [MaxLength(200)]
    public string? Search { get; set; }

    [Range(1, int.MaxValue)]
    public int PageNumber { get; set; } = 1;

    [Range(1, 100)]
    public virtual int PageSize { get; set; } = 20;
}
