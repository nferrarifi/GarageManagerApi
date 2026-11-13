using System.ComponentModel.DataAnnotations;

namespace GarageManagerApi.Contracts.Requests;

public class CarRequest
{
    [Range(1, int.MaxValue)]
    public int CarModelId { get; set; }

    [Required, MaxLength(100)]
    public string LicensePlate { get; set; } = string.Empty;

    public int? Year { get; set; }

    [Range(0, int.MaxValue)]
    public int? MileageKm { get; set; }

    public string? Color { get; set; }
    public string? Description { get; set; }
}
