using MediatR;
using PoultryFarmAPI.Application.Commands.Auth;
using PoultryFarmAPI.Application.Dtos;
using PoultryFarmAPI.Application.Services.Auth;

namespace PoultryFarmAPI.Application.Handlers.CommandHandler.Auth
{
    public class SetPasswordCommandHandler : IRequestHandler<SetPasswordCommand, ResponseDto>
    {
        private readonly IAuthService _authService; 
        public SetPasswordCommandHandler(IAuthService authService) 
        {
            _authService = authService;
        }
        public async Task<ResponseDto> Handle(SetPasswordCommand request, CancellationToken cancellationToken)
        {
            return await _authService.SetPasswordAsyc(request.PasswordDto);
        }
    }
}
