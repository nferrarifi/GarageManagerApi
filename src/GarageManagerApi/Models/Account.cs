using GarageManagerApi.Authorization;
using Microsoft.AspNetCore.Identity;

namespace GarageManagerApi.Models;

public class Account : IdentityUser<Guid>
{
    public Account()
    {
        Id = Guid.NewGuid();
    }

    public int AccessLevelId { get; set; } = AccessLevelIds.ReadOnly;
    public AccessLevel AccessLevel { get; set; } = null!;
}
