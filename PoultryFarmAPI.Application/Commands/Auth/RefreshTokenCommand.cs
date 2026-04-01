using MediatR;
using PoultryFarmAPI.Application.Dtos;

namespace PoultryFarmAPI.Application.Commands.Auth
{
    /// <summary>
    /// Command used for processing the refresh-token request
    /// </summary>
    public class RefreshTokenCommand : IRequest<ResponseDto>
    {
        // Declaring the payload required for re-newal of access-token
        public string RefreshToken { get; set; }
    }
}
