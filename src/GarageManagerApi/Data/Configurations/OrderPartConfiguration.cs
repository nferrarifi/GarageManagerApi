using GarageManagerApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GarageManagerApi.Data.Configurations;

public class OrderPartConfiguration : IEntityTypeConfiguration<OrderPart>
{
    public void Configure(EntityTypeBuilder<OrderPart> builder)
    {
        builder.ToTable("OrderParts", "dbo", table =>
        {
            table.HasCheckConstraint("CK_OrderParts_DescriptionNotBlank", "LEN(LTRIM(RTRIM([Description]))) > 0");
            table.HasCheckConstraint("CK_OrderParts_QuantityPositive", "[Quantity] > 0");
            table.HasCheckConstraint("CK_OrderParts_AmountsNonNegative", "[UnitCost] >= 0 AND [UnitPrice] >= 0");
        });
        builder.HasKey(part => part.OrderPartId);
        builder.Property(part => part.OrderPartId).UseIdentityColumn();
        builder.Property(part => part.Description).IsRequired().HasMaxLength(500);
        builder.Property(part => part.UnitCost).HasPrecision(18, 2);
        builder.Property(part => part.UnitPrice).HasPrecision(18, 2);

        builder.HasOne(part => part.Order)
            .WithMany(order => order.Parts)
            .HasForeignKey(part => part.OrderId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
