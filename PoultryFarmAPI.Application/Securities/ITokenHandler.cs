using PoultryFarmAPI.Domain.Entities;

namespace PoultryFarmAPI.Application.Securities
{
    public interface ITokenHandler
    {
        string GenerateToken(Credential creds);
    }
}
