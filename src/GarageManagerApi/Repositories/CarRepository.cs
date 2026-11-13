using System.Data;
using GarageManagerApi.Data;
using GarageManagerApi.Models;
using Microsoft.EntityFrameworkCore;

namespace GarageManagerApi.Repositories;

public class CarRepository : ICarRepository
{
    private readonly ApplicationDbContext _context;

    public CarRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<(IReadOnlyList<CarReadRow> Items, int Total)> GetPageAsync(
        Guid accountId, int pageNumber, int pageSize, int? customerId = null,
        int? carModelId = null, int? carBrandId = null, string? licensePlate = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(pageNumber, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(pageSize, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(pageSize, 100);

        var query = ActiveCars(accountId).AsNoTracking();
        if (customerId.HasValue)
        {
            query = query.Where(car => car.CustomerId == customerId.Value);
        }

        if (carModelId.HasValue)
        {
            query = query.Where(car => car.CarModelId == carModelId.Value);
        }

        if (carBrandId.HasValue)
        {
            query = query.Where(car => car.CarModel.CarBrandId == carBrandId.Value);
        }

        if (!string.IsNullOrWhiteSpace(licensePlate))
        {
            var plate = licensePlate.Trim().ToUpperInvariant();
            query = query.Where(car => car.LicensePlate.ToUpper().Contains(plate));
        }

        var total = await query.CountAsync(cancellationToken);
        var offset = (long)(pageNumber - 1) * pageSize;
        if (offset >= total)
        {
            return (Array.Empty<CarReadRow>(), total);
        }

        var page = query.OrderBy(car => car.CarId).Skip((int)offset).Take(pageSize);
        var items = await SelectReadRows(page, accountId).ToListAsync(cancellationToken);
        return (items, total);
    }

    public Task<Car?> GetByIdAsync(Guid accountId, int carId, CancellationToken cancellationToken)
    {
        return ActiveCars(accountId).AsNoTracking()
            .SingleOrDefaultAsync(car => car.CarId == carId, cancellationToken);
    }

    public Task<CarReadRow?> GetDetailAsync(Guid accountId, int carId, CancellationToken cancellationToken)
    {
        var query = ActiveCars(accountId).AsNoTracking().Where(car => car.CarId == carId);
        return SelectReadRows(query, accountId).SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<Car?> CreateAsync(Guid accountId, Car car, CancellationToken cancellationToken)
    {
        // Keep the customer ownership and archive checks valid until the insert commits.
        await using var transaction = await _context.Database
            .BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        var ownsCustomer = await _context.Customers.AnyAsync(customer =>
            customer.CustomerId == car.CustomerId && customer.AccountId == accountId &&
            customer.ArchivedAtUtc == null, cancellationToken);
        if (!ownsCustomer)
        {
            return null;
        }

        var newCar = new Car
        {
            CustomerId = car.CustomerId,
            CarModelId = car.CarModelId,
            LicensePlate = car.LicensePlate.Trim().ToUpperInvariant(),
            Year = car.Year,
            MileageKm = car.MileageKm,
            Color = car.Color,
            Description = car.Description
        };
        _context.Cars.Add(newCar);
        await _context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return newCar;
    }

    public async Task<bool> UpdateAsync(Guid accountId, Car car, CancellationToken cancellationToken)
    {
        var plate = car.LicensePlate.Trim().ToUpperInvariant();
        var affected = await ActiveCars(accountId).Where(item => item.CarId == car.CarId)
            .ExecuteUpdateAsync(update => update
                .SetProperty(item => item.CarModelId, car.CarModelId)
                .SetProperty(item => item.LicensePlate, plate)
                .SetProperty(item => item.Year, car.Year)
                .SetProperty(item => item.MileageKm, car.MileageKm)
                .SetProperty(item => item.Color, car.Color)
                .SetProperty(item => item.Description, car.Description), cancellationToken);
        return affected != 0;
    }

    public async Task<bool> ArchiveAsync(Guid accountId, int carId, DateTimeOffset archivedAtUtc,
        CancellationToken cancellationToken)
    {
        var affected = await ActiveCars(accountId).Where(car => car.CarId == carId)
            .ExecuteUpdateAsync(update => update.SetProperty(car => car.ArchivedAtUtc, archivedAtUtc), cancellationToken);
        return affected != 0;
    }

    private IQueryable<CarReadRow> SelectReadRows(IQueryable<Car> cars, Guid accountId)
    {
        return cars.Select(car => new CarReadRow(car, car.CarModel.CarModelName, car.CarModel.CarBrandId,
            car.CarModel.CarBrand.CarBrandName,
            _context.Orders.Count(order => order.CarId == car.CarId && order.Customer.AccountId == accountId)));
    }

    private IQueryable<Car> ActiveCars(Guid accountId)
    {
        return _context.Cars.Where(car => car.Customer.AccountId == accountId &&
            car.Customer.ArchivedAtUtc == null && car.ArchivedAtUtc == null);
    }
}
