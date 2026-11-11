using System.ComponentModel.DataAnnotations;

namespace GarageManagerApi.Contracts.Requests;

public class OrderRequest
{
    [Required]
    public decimal? OrderTotal { get; set; }
    public string? Description { get; set; }
}
