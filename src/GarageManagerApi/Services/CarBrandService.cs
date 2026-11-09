using GarageManagerApi.Contracts.Responses;
using GarageManagerApi.Models;
using GarageManagerApi.Repositories;

namespace GarageManagerApi.Services;

public class CarBrandService : ICarBrandService
{
    private readonly ICarBrandRepository _repository;

    public CarBrandService(ICarBrandRepository repository)
    {
        _repository = repository;
    }

    public async Task<ServiceResult<CarBrandResponse>> GetByIdAsync(
        int id, CancellationToken cancellationToken = default)
    {
        var brand = await _repository.GetByIdAsync(id, cancellationToken);
        if (brand is null)
        {
            return new ServiceResult<CarBrandResponse>(false,
                $"Car brand with ID {id} was not found.", errorType: ServiceErrorType.NotFound);
        }

        return new ServiceResult<CarBrandResponse>(true,
            data: new CarBrandResponse(brand.CarBrandId, brand.CarBrandName));
    }

    public async Task<ServiceResult<IReadOnlyList<CarBrandResponse>>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var brands = await _repository.GetAllAsync(cancellationToken);
        IReadOnlyList<CarBrandResponse> response = brands
            .Select(brand => new CarBrandResponse(brand.CarBrandId, brand.CarBrandName))
            .ToList();

        return new ServiceResult<IReadOnlyList<CarBrandResponse>>(true, data: response);
    }
}
