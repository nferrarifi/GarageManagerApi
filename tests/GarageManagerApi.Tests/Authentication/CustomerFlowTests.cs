using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using GarageManagerApi.Authorization;
using GarageManagerApi.Contracts.Responses;
using GarageManagerApi.Data;
using GarageManagerApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace GarageManagerApi.Tests.Authentication;

public class CustomerFlowTests
{
    [Fact]
    public async Task CustomerCrud_ScopesRecordsToAccountAndKeepsDeletedRows()
    {
        var account = TokenTests.CreateAccount();
        account.AccessLevelId = AccessLevelIds.CanDelete;
        account.AccessLevel = new AccessLevel { AccessLevelId = AccessLevelIds.CanDelete, AccessLevelName = AccessPolicies.CanDelete };
        var users = AuthenticationFlowTests.CreateUsers();
        users.Setup(manager => manager.FindByEmailAsync(account.Email!)).ReturnsAsync(account);
        users.Setup(manager => manager.CheckPasswordAsync(account, "ExamplePassword123!")).ReturnsAsync(true);
        users.Setup(manager => manager.ResetAccessFailedCountAsync(account)).ReturnsAsync(IdentityResult.Success);
        using var server = AuthenticationFlowTests.CreateServer(account, users.Object);
        using var client = AuthenticationFlowTests.CreateClient(server);
        using var scope = server.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var otherAccount = new Account { Email = "other@example.com", NormalizedEmail = "OTHER@EXAMPLE.COM" };
        var otherCustomer = new Customer { Account = otherAccount, CustomerName = "Other Ana" };
        context.Customers.Add(otherCustomer);
        context.Customers.Add(new Customer { AccountId = account.Id, CustomerName = "Bruno" });
        await context.SaveChangesAsync();

        using var login = await client.PostAsJsonAsync("/api/Auth/login",
            new { email = account.Email, password = "ExamplePassword123!" });
        login.EnsureSuccessStatusCode();
        var tokens = await login.Content.ReadFromJsonAsync<ApiResponse<AccessTokenResponse>>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokens!.Result!.AccessToken);

        using var created = await client.PostAsJsonAsync("/api/Customers",
            new { customerName = "  Ana  ", email = "", accountId = otherAccount.Id });
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var customer = (await created.Content.ReadFromJsonAsync<ApiResponse<CustomerResponse>>())!.Result!;
        Assert.Equal("Ana", customer.CustomerName);
        Assert.False(customer.IsBusiness);
        Assert.Null(customer.Email);
        var modelId = await context.CarModels.Select(model => model.CarModelId).FirstAsync();
        var car = new Car { CustomerId = customer.CustomerId, CarModelId = modelId, LicensePlate = "AB123CD" };
        context.Cars.AddRange(car, new Car
        {
            CustomerId = customer.CustomerId, CarModelId = modelId, LicensePlate = "AB456CD",
            ArchivedAtUtc = DateTimeOffset.UtcNow
        });
        context.Orders.Add(new Order { CustomerId = customer.CustomerId, Car = car, OrderStatusId = OrderStatus.CancelledId });
        await context.SaveChangesAsync();
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync(created.Headers.Location)).StatusCode);

        var foreignUrl = $"/api/Customers/{otherCustomer.CustomerId}";
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync(foreignUrl)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound,
            (await client.PutAsJsonAsync(foreignUrl, new { customerName = "Changed" })).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.DeleteAsync(foreignUrl)).StatusCode);

        var ownUrl = $"/api/Customers/{customer.CustomerId}";
        Assert.Equal(HttpStatusCode.OK,
            (await client.PutAsJsonAsync(ownUrl, new { customerName = "Ana Pérez" })).StatusCode);
        const string listUrl = "/api/Customers?search=%20aNa%20&pageNumber=1&pageSize=1";
        var page = (await client.GetFromJsonAsync<ApiResponse<PagedResult<CustomerListItemResponse>>>(listUrl))!.Result!;
        Assert.Equal(1, page.ItemsTotal);
        var item = Assert.Single(page.Items);
        Assert.Equal("Ana Pérez", item.CustomerName);
        Assert.Equal(1, item.VehicleCount);
        Assert.Equal(1, item.OrderCount);

        Assert.Equal(HttpStatusCode.NoContent, (await client.DeleteAsync(ownUrl)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync(ownUrl)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound,
            (await client.PutAsJsonAsync(ownUrl, new { customerName = "Changed" })).StatusCode);
        var afterDelete = (await client.GetFromJsonAsync<ApiResponse<PagedResult<CustomerListItemResponse>>>(listUrl))!.Result!;
        Assert.Equal(0, afterDelete.ItemsTotal);
        Assert.Empty(afterDelete.Items);
        var archived = await context.Customers.AsNoTracking().SingleAsync(row => row.CustomerId == customer.CustomerId);
        Assert.Equal(account.Id, archived.AccountId);
        Assert.NotNull(archived.ArchivedAtUtc);
    }
}
