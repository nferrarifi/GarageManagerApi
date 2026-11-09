using GarageManagerApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GarageManagerApi.Data.Configurations;

public class CarModelConfiguration : IEntityTypeConfiguration<CarModel>
{
    public void Configure(EntityTypeBuilder<CarModel> builder)
    {
        builder.ToTable("CarModels", "dbo", table =>
            table.HasCheckConstraint("CK_CarModels_NameNotBlank",
                "LEN(LTRIM(RTRIM([CarModelName]))) > 0"));
        builder.HasKey(model => model.CarModelId);
        builder.Property(model => model.CarModelId).UseIdentityColumn();
        builder.Property(model => model.CarModelName).IsRequired().HasMaxLength(100);
        builder.HasIndex(model => new { model.CarBrandId, model.CarModelName }).IsUnique();

        builder.HasOne(model => model.CarBrand)
            .WithMany(brand => brand.CarModels)
            .HasForeignKey(model => model.CarBrandId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasData(CarModelSeedData.All);
    }
}
