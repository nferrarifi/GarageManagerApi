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

    public Task<bool> ExistsAsync(int id, CancellationToken cancellationToken)
    {
        return _context.CarModels.AnyAsync(model => model.CarModelId == id, cancellationToken);
    }

    public async Task<(IReadOnlyList<CarModel> Items, int Total)> GetPageAsync(int? brandId, int pageNumber, int pageSize, string? search, CancellationToken cancellationToken)
    {
        var query = _context.CarModels.AsNoTracking();
        if (brandId.HasValue)
        {
            query = query.Where(model => model.CarBrandId == brandId.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToUpperInvariant();
            query = query.Where(model => model.CarModelName.ToUpper().Contains(term));
        }

        var ordered = query.OrderBy(model => model.CarModelName).ThenBy(model => model.CarModelId);
        if (pageSize == 0)
        {
            var allItems = await ordered.ToListAsync(cancellationToken);
            return (allItems, allItems.Count);
        }

        var total = await query.CountAsync(cancellationToken);
        var offset = (long)(pageNumber - 1) * pageSize;
        if (offset >= total)
        {
            return (Array.Empty<CarModel>(), total);
        }

        var items = await ordered.Skip((int)offset).Take(pageSize).ToListAsync(cancellationToken);
        return (items, total);
    }
}
