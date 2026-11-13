using System.Net.Http.Headers;
using System.Net.Http.Json;
using GarageManagerApi.Contracts.Responses;
using Microsoft.AspNetCore.Identity;
using Moq;

namespace GarageManagerApi.Tests.Authentication;

public class CatalogPaginationTests
{
    [Fact]
    public async Task ZeroPageSize_ReturnsAllMatchingCatalogEntries()
    {
        var account = TokenTests.CreateAccount();
        var users = AuthenticationFlowTests.CreateUsers();
        users.Setup(manager => manager.FindByEmailAsync(account.Email!)).ReturnsAsync(account);
        users.Setup(manager => manager.CheckPasswordAsync(account, "ExamplePassword123!")).ReturnsAsync(true);
        users.Setup(manager => manager.ResetAccessFailedCountAsync(account)).ReturnsAsync(IdentityResult.Success);
        using var server = AuthenticationFlowTests.CreateServer(account, users.Object);
        using var client = AuthenticationFlowTests.CreateClient(server);
        using var login = await client.PostAsJsonAsync("/api/Auth/login",
            new { email = account.Email, password = "ExamplePassword123!" });
        login.EnsureSuccessStatusCode();
        var tokens = await login.Content.ReadFromJsonAsync<ApiResponse<AccessTokenResponse>>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokens!.Result!.AccessToken);

        var brands = (await client.GetFromJsonAsync<ApiResponse<PagedResult<CarBrandResponse>>>(
            "/api/CarBrands?pageSize=0&pageNumber=2"))!.Result!;
        Assert.True(brands.ItemsTotal > 100);
        Assert.Equal(brands.ItemsTotal, brands.Items.Count());
        Assert.Equal(brands.ItemsTotal, brands.PageSize);
        Assert.Equal(1, brands.PageNumber);
        Assert.Equal(1, brands.PageTotal);

        var models = (await client.GetFromJsonAsync<ApiResponse<PagedResult<CarModelResponse>>>(
            "/api/CarModels?brandId=122&pageSize=0&search=corolla"))!.Result!;
        Assert.NotEmpty(models.Items);
        Assert.All(models.Items, model =>
        {
            Assert.Equal(122, model.CarBrandId);
            Assert.Contains("corolla", model.CarModelName, StringComparison.OrdinalIgnoreCase);
        });
        Assert.Equal(models.ItemsTotal, models.Items.Count());
        Assert.Equal(models.ItemsTotal, models.PageSize);
        Assert.Equal(1, models.PageTotal);

        var empty = (await client.GetFromJsonAsync<ApiResponse<PagedResult<CarModelResponse>>>(
            "/api/CarModels?pageSize=0&search=no-such-model"))!.Result!;
        Assert.Empty(empty.Items);
        Assert.Equal(0, empty.PageSize);
        Assert.Equal(0, empty.PageTotal);
    }
}
