using GarageManagerApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GarageManagerApi.Data.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Orders", "dbo", table =>
        {
            table.HasCheckConstraint("CK_Orders_OrderTotalNonNegative", "[OrderTotal] >= 0");
        });
        builder.HasKey(order => order.OrderId);
        builder.Property(order => order.OrderId).UseIdentityColumn();
        builder.Property(order => order.OrderStatusId).HasDefaultValue(OrderStatus.OpenId);
        builder.Property(order => order.OrderTotal).HasPrecision(18, 2);

        builder.HasOne(order => order.Customer)
            .WithMany()
            .HasForeignKey(order => order.CustomerId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(order => order.Car)
            .WithMany()
            .HasForeignKey(order => order.CarId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(order => order.OrderStatus)
            .WithMany()
            .HasForeignKey(order => order.OrderStatusId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
