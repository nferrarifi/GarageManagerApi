using GarageManagerApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GarageManagerApi.Data.Configurations;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers", "dbo", table =>
            table.HasCheckConstraint("CK_Customers_NameNotBlank",
                "LEN(LTRIM(RTRIM([CustomerName]))) > 0"));
        builder.HasKey(customer => customer.CustomerId);
        builder.Property(customer => customer.CustomerId).UseIdentityColumn();
        builder.Property(customer => customer.CustomerName).IsRequired().HasMaxLength(200);
        builder.Property(customer => customer.IsBusiness).HasDefaultValue(false);
        builder.Property(customer => customer.PhoneNumber).HasMaxLength(50);
        builder.Property(customer => customer.Email).HasMaxLength(254);

        builder.HasOne(customer => customer.Account)
            .WithMany()
            .HasForeignKey(customer => customer.AccountId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
