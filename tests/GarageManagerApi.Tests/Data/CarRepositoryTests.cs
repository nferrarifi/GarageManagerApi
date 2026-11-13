using GarageManagerApi.Data;
using GarageManagerApi.Contracts.Requests;
using GarageManagerApi.Models;
using GarageManagerApi.Repositories;
using GarageManagerApi.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace GarageManagerApi.Tests.Data;

public class CarRepositoryTests
{
    [Fact]
    public async Task CarOperations_RespectAccountOwnershipAndArchiveState()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        connection.CreateFunction("LEN", (string value) => value.TrimEnd().Length);
        var options = new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlite(connection).Options;
        await using var context = new ApplicationDbContext(options);
        await context.Database.EnsureCreatedAsync();
        var owner = new Account { Email = "owner@example.com", NormalizedEmail = "OWNER@EXAMPLE.COM" };
        var other = new Account { Email = "other@example.com", NormalizedEmail = "OTHER@EXAMPLE.COM" };
        var customer = new Customer { Account = owner, CustomerName = "Ana" };
        var otherCustomer = new Customer { Account = other, CustomerName = "Bruno" };
        context.Customers.AddRange(customer, otherCustomer);
        await context.SaveChangesAsync();
        var model = await context.CarModels.Include(item => item.CarBrand).OrderBy(item => item.CarModelId).FirstAsync();
        var repository = new CarRepository(context);
        var input = new Car { CustomerId = customer.CustomerId, CarModelId = model.CarModelId, LicensePlate = " ab123cd " };
        var cancellationToken = CancellationToken.None;

        Assert.Null(await repository.CreateAsync(other.Id, input, cancellationToken));
        var car = Assert.IsType<Car>(await repository.CreateAsync(owner.Id, input, cancellationToken));
        Assert.Equal("AB123CD", car.LicensePlate);
        Assert.Null(car.Year);
        context.Orders.AddRange(
            new Order { CarId = car.CarId, CustomerId = customer.CustomerId },
            new Order { CarId = car.CarId, CustomerId = customer.CustomerId, OrderStatusId = OrderStatus.CancelledId },
            new Order { CarId = car.CarId, CustomerId = otherCustomer.CustomerId });
        await context.SaveChangesAsync();

        var service = new CarService(repository, new CarModelRepository(context), TimeProvider.System);
        var detail = await service.GetByIdAsync(owner.Id, car.CarId, cancellationToken);
        Assert.True(detail.Success);
        Assert.Equal(model.CarModelName, detail.Data!.CarModelName);
        Assert.Equal(model.CarBrandId, detail.Data.CarBrandId);
        Assert.Equal(model.CarBrand.CarBrandName, detail.Data.CarBrandName);
        Assert.Equal(2, detail.Data.OrderCount);

        var list = await service.GetAllAsync(owner.Id, new CarQueryRequest { PageSize = 1 }, cancellationToken);
        Assert.True(list.Success);
        Assert.Equal(detail.Data, Assert.Single(list.Data!.Items));
        Assert.Null(await repository.GetByIdAsync(other.Id, car.CarId, cancellationToken));
        Assert.False(await repository.UpdateAsync(other.Id, car, cancellationToken));
        Assert.False(await repository.ArchiveAsync(other.Id, car.CarId, DateTimeOffset.UtcNow, cancellationToken));

        var (matches, total) = await repository.GetPageAsync(owner.Id, 1, 20,
            customerId: customer.CustomerId, carModelId: model.CarModelId, carBrandId: model.CarBrandId,
            licensePlate: "123cd");
        Assert.Equal(1, total);
        Assert.Equal(car.CarId, Assert.Single(matches).Car.CarId);
        Assert.Empty((await repository.GetPageAsync(owner.Id, 1, 20, customerId: otherCustomer.CustomerId)).Items);
        Assert.Empty((await repository.GetPageAsync(other.Id, 1, 20)).Items);
        Assert.Empty((await repository.GetPageAsync(owner.Id, 1, 20, licensePlate: "ZZZ")).Items);

        car.MileageKm = 1500;
        car.Year = 2021;
        Assert.True(await repository.UpdateAsync(owner.Id, car, cancellationToken));
        var updated = await service.GetByIdAsync(owner.Id, car.CarId, cancellationToken);
        Assert.Equal(1500, updated.Data!.MileageKm);
        Assert.Equal(2021, updated.Data.Year);

        customer.ArchivedAtUtc = DateTimeOffset.UtcNow;
        await context.SaveChangesAsync();
        Assert.Empty((await repository.GetPageAsync(owner.Id, 1, 20)).Items);
        Assert.Null(await repository.CreateAsync(owner.Id, input, cancellationToken));
        Assert.False(await repository.UpdateAsync(owner.Id, car, cancellationToken));

        customer.ArchivedAtUtc = null;
        await context.SaveChangesAsync();
        Assert.True(await repository.ArchiveAsync(owner.Id, car.CarId, DateTimeOffset.UtcNow, cancellationToken));
        Assert.Null(await repository.GetByIdAsync(owner.Id, car.CarId, cancellationToken));
        Assert.Equal(0, (await repository.GetPageAsync(owner.Id, 1, 20)).Total);
        Assert.NotNull((await context.Cars.AsNoTracking().SingleAsync()).ArchivedAtUtc);
    }
}
