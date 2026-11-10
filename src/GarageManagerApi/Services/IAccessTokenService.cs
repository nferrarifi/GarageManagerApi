using GarageManagerApi.Contracts.Responses;
using GarageManagerApi.Models;

namespace GarageManagerApi.Services;

public interface IAccessTokenService
{
    AccessTokenResponse Issue(Account account, Guid sessionId);
}
