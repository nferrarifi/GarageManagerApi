using GarageManagerApi.Data;
using GarageManagerApi.Models;
using Microsoft.EntityFrameworkCore;

namespace GarageManagerApi.Repositories;

public class CarBrandRepository : ICarBrandRepository
{
    private readonly ApplicationDbContext _context;

    public CarBrandRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<CarBrand?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return _context.CarBrands
            .AsNoTracking()
            .SingleOrDefaultAsync(brand => brand.CarBrandId == id, cancellationToken);
    }

    public async Task<IReadOnlyList<CarBrand>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.CarBrands
            .AsNoTracking()
            .OrderBy(brand => brand.CarBrandName)
            .ToListAsync(cancellationToken);
    }
}
