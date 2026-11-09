namespace GarageManagerApi.Models;

public class CarBrand
{
    public int CarBrandId { get; set; }
    public string CarBrandName { get; set; } = string.Empty;

    public ICollection<CarModel> CarModels { get; set; } = new List<CarModel>();
}
