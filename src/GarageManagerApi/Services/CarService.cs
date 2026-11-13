using System.ComponentModel.DataAnnotations;
using GarageManagerApi.Contracts.Requests;
using GarageManagerApi.Contracts.Responses;
using GarageManagerApi.Models;
using GarageManagerApi.Repositories;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace GarageManagerApi.Services;

public class CarService : ICarService
{
    private readonly ICarRepository _repository;
    private readonly ICarModelRepository _models;
    private readonly TimeProvider _time;

    public CarService(ICarRepository repository, ICarModelRepository models, TimeProvider time)
    {
        _repository = repository;
        _models = models;
        _time = time;
    }

    public async Task<ServiceResult<PagedResult<CarDetailResponse>>> GetAllAsync(
        Guid accountId, CarQueryRequest query, CancellationToken cancellationToken)
    {
        var error = GetValidationError(query);
        if (error is not null)
        {
            return new(false, error, errorType: ServiceErrorType.Validation);
        }

        var (items, total) = await _repository.GetPageAsync(accountId, query.PageNumber, query.PageSize,
            query.CustomerId, query.CarModelId, query.CarBrandId, query.Search, cancellationToken);
        var page = PagedResult<CarDetailResponse>.Create(items.Select(ToDetailResponse).ToList(), total, query.PageNumber, query.PageSize);
        return new(true, data: page);
    }

    public async Task<ServiceResult<CarDetailResponse>> GetByIdAsync(Guid accountId, int id, CancellationToken cancellationToken)
    {
        var row = await _repository.GetDetailAsync(accountId, id, cancellationToken);
        if (row is null)
        {
            return NotFound<CarDetailResponse>();
        }

        return new(true, data: ToDetailResponse(row));
    }

    public async Task<ServiceResult<CarResponse>> CreateAsync(Guid accountId, CreateCarRequest request,
        CancellationToken cancellationToken)
    {
        var error = await ValidateCarAsync(request, cancellationToken);
        if (error is not null)
        {
            return new(false, error, errorType: ServiceErrorType.Validation);
        }

        var car = ToCar(request, request.CustomerId);
        try
        {
            var created = await _repository.CreateAsync(accountId, car, cancellationToken);
            if (created is null)
            {
                return new(false, "Customer not found.", errorType: ServiceErrorType.NotFound);
            }

            return new(true, data: ToResponse(created));
        }
        catch (DbUpdateException exception) when (IsDuplicatePlate(exception.InnerException))
        {
            return DuplicatePlate();
        }
    }

    public async Task<ServiceResult<CarResponse>> UpdateAsync(Guid accountId, int id, CarRequest request,
        CancellationToken cancellationToken)
    {
        var existing = await _repository.GetByIdAsync(accountId, id, cancellationToken);
        if (existing is null)
        {
            return NotFound<CarResponse>();
        }

        var error = await ValidateCarAsync(request, cancellationToken);
        if (error is not null)
        {
            return new(false, error, errorType: ServiceErrorType.Validation);
        }

        var car = ToCar(request, existing.CustomerId);
        car.CarId = id;
        try
        {
            var updated = await _repository.UpdateAsync(accountId, car, cancellationToken);
            return updated ? new(true, data: ToResponse(car)) : NotFound<CarResponse>();
        }
        catch (SqlException exception) when (IsDuplicatePlate(exception))
        {
            return DuplicatePlate();
        }
    }

    public async Task<ServiceResult<bool>> DeleteAsync(Guid accountId, int id, CancellationToken cancellationToken)
    {
        var archived = await _repository.ArchiveAsync(accountId, id, _time.GetUtcNow(), cancellationToken);
        return archived ? new(true) : NotFound<bool>();
    }

    private async Task<string?> ValidateCarAsync(CarRequest request, CancellationToken cancellationToken)
    {
        var error = GetValidationError(request);
        if (error is not null)
        {
            return error;
        }

        var modelExists = await _models.ExistsAsync(request.CarModelId, cancellationToken);
        return modelExists ? null : "Car model not found.";
    }

    private static string? GetValidationError(object request)
    {
        var errors = new List<ValidationResult>();
        Validator.TryValidateObject(request, new ValidationContext(request), errors, validateAllProperties: true);
        return errors.FirstOrDefault()?.ErrorMessage;
    }

    private static Car ToCar(CarRequest request, int customerId)
    {
        return new Car
        {
            CustomerId = customerId,
            CarModelId = request.CarModelId,
            LicensePlate = request.LicensePlate.Trim().ToUpperInvariant(),
            Year = request.Year,
            MileageKm = request.MileageKm,
            Color = TrimOptional(request.Color),
            Description = TrimOptional(request.Description)
        };
    }

    private static string? TrimOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    private static CarDetailResponse ToDetailResponse(CarReadRow row)
    {
        var car = row.Car;
        return new CarDetailResponse(car.CarId, car.CustomerId, car.CarModelId, car.LicensePlate,
            car.Year, car.MileageKm, car.Color, car.Description, row.CarModelName, row.CarBrandId, row.CarBrandName, row.OrderCount);
    }

    private static CarResponse ToResponse(Car car)
    {
        return new CarResponse(car.CarId, car.CustomerId, car.CarModelId, car.LicensePlate, car.Year, car.MileageKm, car.Color, car.Description);
    }

    private static ServiceResult<T> NotFound<T>()
    {
        return new(false, "Car not found.", errorType: ServiceErrorType.NotFound);
    }

    private static bool IsDuplicatePlate(Exception? exception)
    {
        return exception is SqlException { Number: 2601 or 2627 };
    }

    private static ServiceResult<CarResponse> DuplicatePlate()
    {
        return new(false, "A car with this license plate already exists for this customer.", errorType: ServiceErrorType.Conflict);
    }
}
