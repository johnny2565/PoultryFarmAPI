using MediatR;
using PoultryFarmAPI.Application.Dtos;

namespace PoultryFarmAPI.Application.Commands.Auth
{
    /// <summary>
    /// Command used for proccessing 
    /// </summary>
    public class SetPasswordCommand : IRequest<ResponseDto>
    {
        // Payload to passed in request
        public SetPasswordDto PasswordDto { get; set; }
    }
}
