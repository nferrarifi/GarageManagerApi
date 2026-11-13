namespace GarageManagerApi.Models;

public class Car
{
    public int CarId { get; set; }
    public int CustomerId { get; set; }
    public int CarModelId { get; set; }
    public string LicensePlate { get; set; } = string.Empty;
    public int? Year { get; set; }
    public int? MileageKm { get; set; }
    public string? Color { get; set; }
    public string? Description { get; set; }
    public DateTimeOffset? ArchivedAtUtc { get; set; }

    public CarModel CarModel { get; set; } = null!;
    public Customer Customer { get; set; } = null!;
}
