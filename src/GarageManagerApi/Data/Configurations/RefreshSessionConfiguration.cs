using GarageManagerApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GarageManagerApi.Data.Configurations;

public class RefreshSessionConfiguration : IEntityTypeConfiguration<RefreshSession>
{
    public void Configure(EntityTypeBuilder<RefreshSession> builder)
    {
        builder.ToTable("RefreshSessions", "dbo");
        builder.HasKey(session => session.RefreshSessionId);
        builder.Property(session => session.RefreshSessionId).ValueGeneratedNever();
        builder.Property(session => session.SecurityStamp).IsRequired().HasMaxLength(256);
        builder.HasOne<Account>().WithMany().HasForeignKey(session => session.AccountId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(session => session.ExpiresAtUtc);
    }
}
