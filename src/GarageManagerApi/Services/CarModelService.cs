using GarageManagerApi.Contracts.Requests;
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

    public async Task<ServiceResult<PagedResult<CarModelResponse>>> GetAllAsync(
        int? brandId, PagedQueryRequest query, CancellationToken cancellationToken = default)
    {
        if (query.PageNumber < 1 || query.PageSize is < 0 or > 100)
        {
            return new(false, "Page number must be positive and page size must be between 0 and 100.",
                errorType: ServiceErrorType.Validation);
        }

        if (brandId.HasValue)
        {
            var brand = await _brandRepository.GetByIdAsync(brandId.Value, cancellationToken);
            if (brand is null)
            {
                return new ServiceResult<PagedResult<CarModelResponse>>(false,
                    $"Car brand with ID {brandId} was not found.", errorType: ServiceErrorType.NotFound);
            }
        }

        var (models, total) = await _repository.GetPageAsync(
            brandId, query.PageNumber, query.PageSize, query.Search, cancellationToken);
        var items = models.Select(model => new CarModelResponse(model.CarModelId, model.CarModelName, model.CarBrandId)).ToList();
        var page = query.PageSize == 0
            ? PagedResult<CarModelResponse>.Create(items, total, 1, total)
            : PagedResult<CarModelResponse>.Create(items, total, query.PageNumber, query.PageSize);
        return new(true, data: page);
    }
}
