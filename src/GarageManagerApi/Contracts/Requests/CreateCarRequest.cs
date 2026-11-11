using System.ComponentModel.DataAnnotations;

namespace GarageManagerApi.Contracts.Requests;

public class CreateCarRequest : CarRequest
{
    [Range(1, int.MaxValue)]
    public int CustomerId { get; set; }
}
