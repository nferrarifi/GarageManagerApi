using GarageManagerApi.Models;
using GarageManagerApi.Repositories;
using GarageManagerApi.Services;
using Moq;

namespace GarageManagerApi.Tests.Services;

public class CarModelServiceTests
{
    [Fact]
    public async Task MissingBrand_ReturnsNotFoundWithoutQueryingModels()
    {
        using var cancellation = new CancellationTokenSource();
        var brands = new Mock<ICarBrandRepository>();
        var models = new Mock<ICarModelRepository>(MockBehavior.Strict);
        brands.Setup(repository => repository.GetByIdAsync(999, cancellation.Token))
            .ReturnsAsync((CarBrand?)null);
        var service = new CarModelService(models.Object, brands.Object);

        var result = await service.GetByBrandIdAsync(999, cancellation.Token);

        Assert.False(result.Success);
        Assert.Equal(ServiceErrorType.NotFound, result.ErrorType);
        Assert.Null(result.Data);
        brands.VerifyAll();
        models.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ExistingBrand_ReturnsSuccessfulListEvenWhenEmpty(bool hasModels)
    {
        using var cancellation = new CancellationTokenSource();
        var brands = new Mock<ICarBrandRepository>();
        var models = new Mock<ICarModelRepository>();
        brands.Setup(repository => repository.GetByIdAsync(10, cancellation.Token))
            .ReturnsAsync(new CarBrand { CarBrandId = 10, CarBrandName = "BAIC" });
        IReadOnlyList<CarModel> entries = hasModels
            ? new[] { new CarModel { CarModelId = 437, CarBrandId = 10, CarModelName = "X35" } }
            : Array.Empty<CarModel>();
        models.Setup(repository => repository.GetByBrandIdAsync(10, cancellation.Token))
            .ReturnsAsync(entries);
        var service = new CarModelService(models.Object, brands.Object);

        var result = await service.GetByBrandIdAsync(10, cancellation.Token);

        Assert.True(result.Success);
        Assert.Null(result.ErrorType);
        Assert.NotNull(result.Data);
        if (hasModels)
        {
            var response = Assert.Single(result.Data);
            Assert.Equal(437, response.CarModelId);
            Assert.Equal(10, response.CarBrandId);
            Assert.Equal("X35", response.CarModelName);
        }
        else
        {
            Assert.Empty(result.Data);
        }
        brands.VerifyAll();
        models.VerifyAll();
    }
}
