using GarageManagerApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GarageManagerApi.Data.Configurations;

public class OrderStatusConfiguration : IEntityTypeConfiguration<OrderStatus>
{
    public void Configure(EntityTypeBuilder<OrderStatus> builder)
    {
        builder.ToTable("OrderStatuses", "dbo");
        builder.HasKey(status => status.OrderStatusId);
        builder.Property(status => status.OrderStatusId).ValueGeneratedNever();
        builder.Property(status => status.OrderStatusName).IsRequired().HasMaxLength(50);
        builder.HasIndex(status => status.OrderStatusName).IsUnique();

        builder.HasData(
            new OrderStatus { OrderStatusId = OrderStatus.OpenId, OrderStatusName = "Open" },
            new OrderStatus { OrderStatusId = OrderStatus.InProgressId, OrderStatusName = "InProgress" },
            new OrderStatus { OrderStatusId = OrderStatus.CompletedId, OrderStatusName = "Completed" },
            new OrderStatus { OrderStatusId = OrderStatus.CancelledId, OrderStatusName = "Cancelled" });
    }
}
