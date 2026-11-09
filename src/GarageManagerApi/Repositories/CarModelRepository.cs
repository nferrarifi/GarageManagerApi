using GarageManagerApi.Data;
using GarageManagerApi.Models;
using Microsoft.EntityFrameworkCore;

namespace GarageManagerApi.Repositories;

public class CarModelRepository : ICarModelRepository
{
    private readonly ApplicationDbContext _context;

    public CarModelRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<CarModel>> GetByBrandIdAsync(
        int brandId, CancellationToken cancellationToken = default)
    {
        return await _context.CarModels
            .AsNoTracking()
            .Where(model => model.CarBrandId == brandId)
            .OrderBy(model => model.CarModelName)
            .ToListAsync(cancellationToken);
    }
}
