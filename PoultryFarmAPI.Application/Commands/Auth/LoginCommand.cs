
using MediatR;
using PoultryFarmAPI.Application.Dtos;

namespace PoultryFarmAPI.Application.Commands.Auth
{
    //LoginCommand used by the handler to process the login operation
    //Implement MediatR IRequest for ResponseDto
    public class LoginCommand : IRequest<ResponseDto>
    {
        //Declaring the property
        public LoginRequestDto LoginRequest { get; set; }
    }
}
