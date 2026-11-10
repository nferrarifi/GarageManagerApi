using GarageManagerApi.Contracts.Responses;
using GarageManagerApi.Controllers;
using GarageManagerApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace GarageManagerApi.Tests.Controllers;

public class BaseApiControllerTests
{
    private readonly TestController _controller = new();

    [Fact]
    public void Success_Returns200WithOriginalData()
    {
        var data = new ExampleResource(42);
        var serviceResult = new ServiceResult<ExampleResource>(true, data: data);

        var result = Assert.IsType<OkObjectResult>(_controller.Map(serviceResult));
        var body = Assert.IsType<ApiResponse<ExampleResource>>(result.Value);

        Assert.Equal(200, result.StatusCode);
        Assert.Equal(200, body.StatusCode);
        Assert.Equal("Success", body.Message);
        Assert.Same(data, body.Result);
        Assert.Empty(body.Errors);
    }

    [Theory]
    [InlineData(ServiceErrorType.Validation, 400)]
    [InlineData(ServiceErrorType.NotFound, 404)]
    [InlineData(ServiceErrorType.Conflict, 409)]
    [InlineData(ServiceErrorType.Unauthorized, 401)]
    [InlineData(null, 500)]
    public void Failure_UsesSameMappingForEveryHelper(
        ServiceErrorType? errorType, int expectedStatus)
    {
        var serviceResult = new ServiceResult<ExampleResource>(
            false, "Operation failed.", errorType: errorType);

        ActionResult[] results =
        [
            _controller.Map(serviceResult),
            _controller.MapCreated(serviceResult),
            _controller.MapNoContent(serviceResult)
        ];

        foreach (var actionResult in results)
        {
            var result = Assert.IsAssignableFrom<ObjectResult>(actionResult);
            var body = Assert.IsType<ApiResponse<ExampleResource>>(result.Value);

            Assert.Equal(expectedStatus, result.StatusCode);
            Assert.Equal(expectedStatus, body.StatusCode);
            Assert.Null(body.Result);
            Assert.Equal(
                expectedStatus == 500
                    ? "An unexpected error occurred."
                    : "Operation failed.",
                body.Message);
        }
    }

    [Fact]
    public void Creation_Returns201WithResourceRouteAndData()
    {
        var data = new ExampleResource(42);
        var serviceResult = new ServiceResult<ExampleResource>(true, data: data);

        var result = Assert.IsType<CreatedAtActionResult>(
            _controller.MapCreated(serviceResult));
        var body = Assert.IsType<ApiResponse<ExampleResource>>(result.Value);

        Assert.Equal(201, result.StatusCode);
        Assert.Equal(201, body.StatusCode);
        Assert.Equal("Created", body.Message);
        Assert.Same(data, body.Result);
        Assert.Equal("GetById", result.ActionName);
        Assert.NotNull(result.RouteValues);
        Assert.Equal(42, result.RouteValues["id"]);
    }

    [Fact]
    public void Deletion_Returns204WithoutBody()
    {
        var serviceResult = new ServiceResult<bool>(true, data: true);

        var result = Assert.IsType<NoContentResult>(
            _controller.MapNoContent(serviceResult));

        Assert.Equal(204, result.StatusCode);
    }

    private sealed record ExampleResource(int Id);

    private sealed class TestController : BaseApiController
    {
        public ActionResult Map<T>(ServiceResult<T> result)
            => HandleServiceResult(result);

        public ActionResult MapCreated(ServiceResult<ExampleResource> result)
            => HandleCreatedServiceResult(
                result, "GetById", resource => new { id = resource.Id });

        public ActionResult MapNoContent<T>(ServiceResult<T> result)
            => HandleNoContentServiceResult(result);
    }
}
