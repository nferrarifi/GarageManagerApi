using GarageManagerApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GarageManagerApi.Data.Configurations;

public class OrderJobConfiguration : IEntityTypeConfiguration<OrderJob>
{
    public void Configure(EntityTypeBuilder<OrderJob> builder)
    {
        builder.ToTable("OrderJobs", "dbo", table =>
        {
            table.HasCheckConstraint("CK_OrderJobs_DescriptionNotBlank", "LEN(LTRIM(RTRIM([Description]))) > 0");
            table.HasCheckConstraint("CK_OrderJobs_AmountsNonNegative", "[Cost] >= 0 AND [Price] >= 0");
        });
        builder.HasKey(job => job.OrderJobId);
        builder.Property(job => job.OrderJobId).UseIdentityColumn();
        builder.Property(job => job.Description).IsRequired().HasMaxLength(500);
        builder.Property(job => job.Cost).HasPrecision(18, 2);
        builder.Property(job => job.Price).HasPrecision(18, 2);

        builder.HasOne(job => job.Order)
            .WithMany(order => order.Jobs)
            .HasForeignKey(job => job.OrderId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
