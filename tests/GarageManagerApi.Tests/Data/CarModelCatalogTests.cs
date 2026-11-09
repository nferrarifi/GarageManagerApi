using GarageManagerApi.Data;
using GarageManagerApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;

namespace GarageManagerApi.Tests.Data;

public class CarModelCatalogTests
{
    [Fact]
    public void ModelSeeds_HaveValidUniqueKeysAndCoverOnlySelectedBrands()
    {
        using var context = new ApplicationDbContext(
            new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=CatalogMetadataOnly;Trusted_Connection=True;")
                .Options);
        var model = context.GetService<IDesignTimeModel>().Model;
        var brands = model.FindEntityType(typeof(CarBrand))!.GetSeedData()
            .ToDictionary(row => (int)row[nameof(CarBrand.CarBrandId)]!,
                row => (string)row[nameof(CarBrand.CarBrandName)]!);
        var seeds = model.FindEntityType(typeof(CarModel))!.GetSeedData().ToList();

        string[] expectedBrands =
        {
            "Chevrolet", "Fiat", "Ford", "Peugeot", "Renault", "Volkswagen",
            "Toyota", "Citroën", "Nissan", "Honda", "Hyundai", "Kia", "Jeep",
            "Mercedes-Benz", "BMW", "Audi", "Chery", "Suzuki", "Mitsubishi",
            "Ram", "BYD", "BAIC", "Alfa Romeo"
        };

        Assert.NotEmpty(seeds);
        Assert.Equal(seeds.Count, seeds.Select(row => row[nameof(CarModel.CarModelId)]).Distinct().Count());
        var uniqueNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var seed in seeds)
        {
            var id = (int)seed[nameof(CarModel.CarModelId)]!;
            var brandId = (int)seed[nameof(CarModel.CarBrandId)]!;
            var name = (string)seed[nameof(CarModel.CarModelName)]!;
            Assert.True(id > 0);
            Assert.True(brands.ContainsKey(brandId), $"Model {id} references missing brand {brandId}.");
            Assert.False(string.IsNullOrWhiteSpace(name));
            Assert.Equal(name.Trim(), name);
            Assert.InRange(name.Length, 1, 100);
            Assert.True(uniqueNames.Add($"{brandId}:{name}"), $"Duplicate model: {brandId}:{name}.");
        }

        var actualBrands = seeds.Select(row => brands[(int)row[nameof(CarModel.CarBrandId)]!])
            .Distinct().OrderBy(name => name).ToArray();
        Assert.Equal(expectedBrands.OrderBy(name => name).ToArray(), actualBrands);
    }
}
