using GarageManagerApi.Contracts.Responses;
using GarageManagerApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace GarageManagerApi.Controllers
{
    public abstract class BaseApiController : ControllerBase
    {

        protected ActionResult HandleCreatedServiceResult<T>(ServiceResult<T> serviceResult,
            string actionName, Func<T, object> routeValues)
        {
            if (!serviceResult.Success)
                return HandleServiceResult(serviceResult);

            return CreatedAtAction(actionName, routeValues(serviceResult.Data!),
                ApiResponse<T>.Success(serviceResult.Data!, 201, "Created"));
        }

        protected ActionResult HandleNoContentServiceResult<T>(ServiceResult<T> serviceResult)
        {
            return serviceResult.Success ? NoContent() : HandleServiceResult(serviceResult);
        }

        protected ActionResult HandleServiceResult<T>(ServiceResult<T> serviceResult)
        {
            if (serviceResult.Success)
            {
                return Ok(ApiResponse<T>.Success(serviceResult.Data!));
            }
            switch (serviceResult.ErrorType)
            {
                case ServiceErrorType.Unauthorized:
                    return Unauthorized(ApiResponse<T>.Fail(401, serviceResult.Error ?? string.Empty));
                case ServiceErrorType.Validation:
                    return BadRequest(ApiResponse<T>.Fail(400, serviceResult.Error ?? string.Empty));
                case ServiceErrorType.Conflict:
                    return Conflict(ApiResponse<T>.Fail(409, serviceResult.Error ?? string.Empty));
                case ServiceErrorType.NotFound:
                    return NotFound(ApiResponse<T>.Fail(404, serviceResult.Error ?? string.Empty));
                default:
                    return StatusCode(500, ApiResponse<T>.Fail(500, "An unexpected error occurred."));
            }
        }

    }
}
