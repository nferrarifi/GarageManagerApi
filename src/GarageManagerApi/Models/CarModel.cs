namespace GarageManagerApi.Models;

public class CarModel
{
    public int CarModelId { get; set; }
    public string CarModelName { get; set; } = string.Empty;
    public int CarBrandId { get; set; }

    public CarBrand CarBrand { get; set; } = null!;
    public IEnumerable<Car> Cars { get; set; } = null!;
}
