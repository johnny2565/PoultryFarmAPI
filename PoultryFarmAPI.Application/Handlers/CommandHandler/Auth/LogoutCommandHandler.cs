using MediatR;
using PoultryFarmAPI.Application.Commands.Auth;
using PoultryFarmAPI.Application.Dtos;
using PoultryFarmAPI.Application.Services.Auth;

namespace PoultryFarmAPI.Application.Handlers.CommandHandler.Auth
{
    /// <summary>
    /// Handler for processing the logout request, this is possible, vai the implementation of MediatR, IRequestHandler
    /// Removes the user login details from database
    /// </summary>
    public class LogoutCommandHandler : IRequestHandler<LogoutCommand, ResponseDto>
    {
        // Injecting Authservice that will be used for processing authentication operations
        private readonly IAuthService _authService;

        // Constructor for evoking and assigining properties at runtime
        public LogoutCommandHandler(IAuthService authService) 
        {
            //Assigning value to the prrivate field
            _authService = authService;
        }

        // Implement handle method from IRequestHandler
        public async Task<ResponseDto> Handle(LogoutCommand request, CancellationToken cancellationToken)
        {
            // Passing the request payload to AuthService for processing
            return await _authService.LogoutAsync(request.RefreshToken);
        }
    }
}
