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

    public async Task<(IReadOnlyList<CarBrand> Items, int Total)> GetPageAsync(
        int pageNumber, int pageSize, string? search, CancellationToken cancellationToken)
    {
        var query = _context.CarBrands.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToUpperInvariant();
            query = query.Where(brand => brand.CarBrandName.ToUpper().Contains(term));
        }

        var ordered = query.OrderBy(brand => brand.CarBrandName).ThenBy(brand => brand.CarBrandId);
        if (pageSize == 0)
        {
            var allItems = await ordered.ToListAsync(cancellationToken);
            return (allItems, allItems.Count);
        }

        var total = await query.CountAsync(cancellationToken);
        var offset = (long)(pageNumber - 1) * pageSize;
        if (offset >= total)
        {
            return (Array.Empty<CarBrand>(), total);
        }

        var items = await ordered.Skip((int)offset).Take(pageSize).ToListAsync(cancellationToken);
        return (items, total);
    }
}
