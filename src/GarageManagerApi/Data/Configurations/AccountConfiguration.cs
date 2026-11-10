using GarageManagerApi.Authorization;
using GarageManagerApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GarageManagerApi.Data.Configurations;

public class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.ToTable("Accounts", "dbo");
        // Identity uses Id in C#; the database exposes the domain name AccountId.
        builder.Property(account => account.Id).HasColumnName("AccountId").ValueGeneratedNever();
        builder.Property(account => account.Email).IsRequired().HasMaxLength(254);
        builder.Property(account => account.NormalizedEmail).IsRequired().HasMaxLength(254);
        builder.HasIndex(account => account.NormalizedEmail)
            .HasDatabaseName("EmailIndex").IsUnique();
        builder.Property(account => account.AccessLevelId).HasDefaultValue(AccessLevelIds.ReadOnly);
        builder.HasOne(account => account.AccessLevel)
            .WithMany()
            .HasForeignKey(account => account.AccessLevelId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
