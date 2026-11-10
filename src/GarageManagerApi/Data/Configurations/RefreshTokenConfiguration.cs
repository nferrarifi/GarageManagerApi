using GarageManagerApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GarageManagerApi.Data.Configurations;

public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.ToTable("RefreshTokens", "dbo");
        builder.HasKey(token => token.RefreshTokenId);
        builder.Property(token => token.RefreshTokenId).ValueGeneratedNever();
        builder.Property(token => token.TokenHash).IsRequired().IsUnicode(false).HasMaxLength(64);
        builder.HasIndex(token => token.TokenHash).IsUnique();
        builder.HasOne<RefreshSession>().WithMany().HasForeignKey(token => token.RefreshSessionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
