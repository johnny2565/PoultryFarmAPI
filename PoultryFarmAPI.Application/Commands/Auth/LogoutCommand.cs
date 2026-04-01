using MediatR;
using PoultryFarmAPI.Application.Dtos;

namespace PoultryFarmAPI.Application.Commands.Auth
{
    /// <summary>
    /// Command used for processing logout request
    /// </summary>
    public class LogoutCommand : IRequest<ResponseDto>
    {
        // Declaring payload
        public string RefreshToken { get; set; }
    }
}
