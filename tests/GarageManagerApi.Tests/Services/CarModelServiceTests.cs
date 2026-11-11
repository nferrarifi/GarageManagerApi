using GarageManagerApi.Contracts.Requests;
using GarageManagerApi.Models;
using GarageManagerApi.Repositories;
using GarageManagerApi.Services;
using Moq;

namespace GarageManagerApi.Tests.Services;

public class CarModelServiceTests
{
    [Fact]
    public async Task OmittedBrand_SearchesModelsWithoutLookingUpABrand()
    {
        var brands = new Mock<ICarBrandRepository>(MockBehavior.Strict);
        var models = new Mock<ICarModelRepository>(MockBehavior.Strict);
        IReadOnlyList<CarModel> entries = new[]
        {
            new CarModel { CarModelId = 1, CarBrandId = 2, CarModelName = "Cross" },
            new CarModel { CarModelId = 2, CarBrandId = 3, CarModelName = "Cross Sport" }
        };
        models.Setup(repository => repository.GetPageAsync(null, 1, 20, "cross", CancellationToken.None))
            .ReturnsAsync((entries, 2));
        var service = new CarModelService(models.Object, brands.Object);

        var result = await service.GetAllAsync(null, new PagedQueryRequest { Search = "cross" });

        Assert.True(result.Success);
        Assert.Equal(2, result.Data!.ItemsTotal);
        Assert.Equal(new[] { 2, 3 }, result.Data.Items.Select(model => model.CarBrandId));
        brands.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task MissingBrand_ReturnsNotFoundWithoutQueryingModels()
    {
        using var cancellation = new CancellationTokenSource();
        var brands = new Mock<ICarBrandRepository>();
        var models = new Mock<ICarModelRepository>(MockBehavior.Strict);
        brands.Setup(repository => repository.GetByIdAsync(999, cancellation.Token))
            .ReturnsAsync((CarBrand?)null);
        var service = new CarModelService(models.Object, brands.Object);

        var result = await service.GetAllAsync(999, new PagedQueryRequest(), cancellation.Token);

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
        var query = new PagedQueryRequest { Search = "x", PageNumber = 2, PageSize = 1 };
        var total = hasModels ? 2 : 0;
        models.Setup(repository => repository.GetPageAsync(10, 2, 1, "x", cancellation.Token))
            .ReturnsAsync((entries, total));
        var service = new CarModelService(models.Object, brands.Object);

        var result = await service.GetAllAsync(10, query, cancellation.Token);

        Assert.True(result.Success);
        Assert.Null(result.ErrorType);
        Assert.NotNull(result.Data);
        Assert.Equal(total, result.Data.ItemsTotal);
        Assert.Equal(2, result.Data.PageNumber);
        Assert.Equal(1, result.Data.PageSize);
        if (hasModels)
        {
            var response = Assert.Single(result.Data.Items);
            Assert.Equal(437, response.CarModelId);
            Assert.Equal(10, response.CarBrandId);
            Assert.Equal("X35", response.CarModelName);
        }
        else
        {
            Assert.Empty(result.Data.Items);
        }
        brands.VerifyAll();
        models.VerifyAll();
    }
}
