using GarageManagerApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GarageManagerApi.Data.Configurations;

public class CarConfiguration : IEntityTypeConfiguration<Car>
{
    public void Configure(EntityTypeBuilder<Car> builder)
    {
        builder.ToTable("Cars", "dbo", table =>
        {
            table.HasCheckConstraint("CK_Cars_LicensePlateNotBlank",
                "LEN(LTRIM(RTRIM([LicensePlate]))) > 0");

            table.HasCheckConstraint("CK_Cars_MileageKm_NonNegative",
                "[MileageKm] >= 0");
        });
        builder.HasKey(model => model.CarId);
        builder.Property(model => model.CarId).UseIdentityColumn();
        builder.Property(model => model.LicensePlate).IsRequired().HasMaxLength(100);
        builder.HasIndex(model => new { model.CustomerId, model.LicensePlate }).IsUnique();
        builder.HasOne(model => model.CarModel)
            .WithMany(model => model.Cars)
            .HasForeignKey(model => model.CarModelId)
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(model => model.Customer)
            .WithMany(model => model.Cars)
            .HasForeignKey(model => model.CustomerId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
