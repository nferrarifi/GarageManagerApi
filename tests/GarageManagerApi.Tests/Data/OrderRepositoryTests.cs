using GarageManagerApi.Data;
using GarageManagerApi.Models;
using GarageManagerApi.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace GarageManagerApi.Tests.Data;

public class OrderRepositoryTests
{
    [Fact]
    public async Task Orders_RequireMatchingOwnershipAndKeepHistoryAfterCancellation()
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
        var modelId = await context.CarModels.Select(model => model.CarModelId).FirstAsync();
        var car = new Car { Customer = customer, CarModelId = modelId, LicensePlate = "AB123CD" };
        context.AddRange(car, otherCustomer);
        await context.SaveChangesAsync();

        var repository = new OrderRepository(context);
        var token = CancellationToken.None;
        var request = new Order { CarId = car.CarId, CustomerId = otherCustomer.CustomerId, OrderTotal = 125m };
        Assert.Null(await repository.CreateAsync(owner.Id, request, token));
        request.CustomerId = customer.CustomerId;
        Assert.Null(await repository.CreateAsync(other.Id, request, token));

        var order = Assert.IsType<Order>(await repository.CreateAsync(owner.Id, request, token));
        Assert.Null(await repository.GetByIdAsync(other.Id, order.OrderId, token));
        Assert.False(await repository.UpdateAsync(other.Id, order, OrderStatus.OpenId, token));
        Assert.False(await repository.CancelAsync(other.Id, order.OrderId, token));
        Assert.Equal(0, (await repository.GetPageAsync(other.Id, 1, 20)).Total);

        order.OrderStatusId = OrderStatus.InProgressId;
        Assert.True(await repository.UpdateAsync(owner.Id, order, OrderStatus.OpenId, token));
        Assert.True(await repository.CancelAsync(owner.Id, order.OrderId, token));
        Assert.False(await repository.UpdateAsync(owner.Id, order, OrderStatus.InProgressId, token));
        var cancelled = Assert.IsType<Order>(await repository.GetByIdAsync(owner.Id, order.OrderId, token));
        Assert.Equal("Cancelled", cancelled.OrderStatus.OrderStatusName);
        Assert.Equal(125m, cancelled.OrderTotal);
        Assert.Equal(4, (await repository.GetStatusesAsync(token)).Count);
    }
}
