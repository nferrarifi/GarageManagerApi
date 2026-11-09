using GarageManagerApi.Contracts.Responses;
using GarageManagerApi.Repositories;

namespace GarageManagerApi.Services;

public class CarModelService : ICarModelService
{
    private readonly ICarModelRepository _repository;
    private readonly ICarBrandRepository _brandRepository;

    public CarModelService(ICarModelRepository repository, ICarBrandRepository brandRepository)
    {
        _repository = repository;
        _brandRepository = brandRepository;
    }

    public async Task<ServiceResult<IReadOnlyList<CarModelResponse>>> GetByBrandIdAsync(
        int brandId, CancellationToken cancellationToken = default)
    {
        var brand = await _brandRepository.GetByIdAsync(brandId, cancellationToken);
        if (brand is null)
        {
            return new ServiceResult<IReadOnlyList<CarModelResponse>>(false,
                $"Car brand with ID {brandId} was not found.", errorType: ServiceErrorType.NotFound);
        }

        var models = await _repository.GetByBrandIdAsync(brandId, cancellationToken);
        IReadOnlyList<CarModelResponse> response = models
            .Select(model => new CarModelResponse(model.CarModelId, model.CarModelName, model.CarBrandId))
            .ToList();

        return new ServiceResult<IReadOnlyList<CarModelResponse>>(true, data: response);
    }
}
