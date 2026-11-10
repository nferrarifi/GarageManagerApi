using GarageManagerApi.Authorization;
using GarageManagerApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GarageManagerApi.Data.Configurations;

public class AccessLevelConfiguration : IEntityTypeConfiguration<AccessLevel>
{
    public void Configure(EntityTypeBuilder<AccessLevel> builder)
    {
        builder.ToTable("AccessLevels", "dbo", table =>
            table.HasCheckConstraint("CK_AccessLevels_NameNotBlank",
                "LEN(LTRIM(RTRIM([AccessLevelName]))) > 0"));
        builder.HasKey(level => level.AccessLevelId);
        builder.Property(level => level.AccessLevelId).ValueGeneratedNever();
        builder.Property(level => level.AccessLevelName).IsRequired().HasMaxLength(50);
        builder.HasIndex(level => level.AccessLevelName).IsUnique();

        // Permanent IDs. Names match the existing access_level claim values.
        builder.HasData(
            new AccessLevel { AccessLevelId = AccessLevelIds.ReadOnly, AccessLevelName = AccessPolicies.ReadOnly },
            new AccessLevel { AccessLevelId = AccessLevelIds.CanWrite, AccessLevelName = AccessPolicies.CanWrite },
            new AccessLevel { AccessLevelId = AccessLevelIds.CanDelete, AccessLevelName = AccessPolicies.CanDelete });
    }
}
