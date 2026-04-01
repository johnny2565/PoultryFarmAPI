using PoultryFarmAPI.Application.Dtos;
using PoultryFarmAPI.Domain.Entities;

namespace PoultryFarmAPI.Application.Services.Auth
{
    public interface IAuthService
    {
        Task<ResponseDto> LoginAuthAsync(LoginRequestDto loginCreds);
        Task<ResponseDto> LogoutAsync(string token);
        Task<ResponseDto> SetPasswordAsyc(SetPasswordDto request);
        string GenerateAuthTokenAsyc(Credential credential);
        Task<ResponseDto> RefreshAuthToken(string token);
        //Task<ResponseDto> CheckRefreshAuthTokenValidityAsync(string token); 
    }
}
