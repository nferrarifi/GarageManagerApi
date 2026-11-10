using GarageManagerApi.Authorization;
using GarageManagerApi.Data;
using GarageManagerApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;

namespace GarageManagerApi.Tests.Data;

public class AccountModelTests
{
    [Fact]
    public void NewAccounts_HaveUniqueGuidKeysAndReadOnlyAccess()
    {
        var first = new Account();
        var second = new Account();

        Assert.NotEqual(Guid.Empty, first.Id);
        Assert.NotEqual(first.Id, second.Id);
        Assert.Equal(AccessLevelIds.ReadOnly, first.AccessLevelId);
    }

    [Fact]
    public void AccountMapping_EnforcesEmailUniquenessAndRequiredAccessLevel()
    {
        using var context = CreateContext();
        var model = context.GetService<IDesignTimeModel>().Model;
        var account = model.FindEntityType(typeof(Account))!;
        var table = StoreObjectIdentifier.Table("Accounts", "dbo");

        Assert.Equal("Accounts", account.GetTableName());
        var key = Assert.Single(account.FindPrimaryKey()!.Properties);
        Assert.Equal(typeof(Guid), key.ClrType);
        Assert.Equal("AccountId", key.GetColumnName(table));
        Assert.Equal(ValueGenerated.Never, key.ValueGenerated);
        Assert.False(account.FindProperty(nameof(Account.Email))!.IsNullable);
        Assert.False(account.FindProperty(nameof(Account.NormalizedEmail))!.IsNullable);
        Assert.Contains(account.GetIndexes(), index => index.IsUnique &&
            index.Properties.Count == 1 && index.Properties[0].Name == nameof(Account.NormalizedEmail));

        var relationship = Assert.Single(account.GetForeignKeys(),
            foreignKey => foreignKey.PrincipalEntityType.ClrType == typeof(AccessLevel));
        Assert.True(relationship.IsRequired);
        Assert.Equal(DeleteBehavior.NoAction, relationship.DeleteBehavior);
        Assert.Equal(AccessLevelIds.ReadOnly,
            account.FindProperty(nameof(Account.AccessLevelId))!.GetDefaultValue());
        Assert.Empty(account.GetSeedData());

        var levels = model.FindEntityType(typeof(AccessLevel))!.GetSeedData()
            .ToDictionary(row => (int)row[nameof(AccessLevel.AccessLevelId)]!,
                row => (string)row[nameof(AccessLevel.AccessLevelName)]!);
        Assert.Equal(3, levels.Count);
        Assert.Equal(AccessPolicies.ReadOnly, levels[AccessLevelIds.ReadOnly]);
        Assert.Equal(AccessPolicies.CanWrite, levels[AccessLevelIds.CanWrite]);
        Assert.Equal(AccessPolicies.CanDelete, levels[AccessLevelIds.CanDelete]);
    }

    private static ApplicationDbContext CreateContext()
    {
        return new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=AccountMetadataOnly;Trusted_Connection=True;")
            .Options);
    }
}
