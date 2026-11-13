using GarageManagerApi.Contracts.Requests;
using GarageManagerApi.Contracts.Responses;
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

    public async Task<ServiceResult<PagedResult<CarBrandResponse>>> GetAllAsync(
        PagedQueryRequest query, CancellationToken cancellationToken = default)
    {
        if (query.PageNumber < 1 || query.PageSize is < 0 or > 100)
        {
            return new(false, "Page number must be positive and page size must be between 0 and 100.",
                errorType: ServiceErrorType.Validation);
        }

        var (brands, total) = await _repository.GetPageAsync(query.PageNumber, query.PageSize, query.Search, cancellationToken);
        var items = brands.Select(brand => new CarBrandResponse(brand.CarBrandId, brand.CarBrandName)).ToList();
        var page = query.PageSize == 0
            ? PagedResult<CarBrandResponse>.Create(items, total, 1, total)
            : PagedResult<CarBrandResponse>.Create(items, total, query.PageNumber, query.PageSize);
        return new(true, data: page);
    }
}
