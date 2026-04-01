using MediatR;
using PoultryFarmAPI.Application.Commands.Auth;
using PoultryFarmAPI.Application.Dtos;
using PoultryFarmAPI.Application.Services.Auth;

namespace PoultryFarmAPI.Application.Handlers.CommandHandler.Auth
{
    /// <summary>
    /// Handler for processing generation of new access-token using refresh
    /// Implements IRequestHandler for MediatR
    /// </summary>
    public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, ResponseDto>
    {
        // Injecting AuthService variable used for processing auth related operation
        private readonly IAuthService _authService;
        
        // Constructing the services and evoking the required objects
        public RefreshTokenCommandHandler(IAuthService authService)
        {
            // Asssigning authService to a private field for operational purpose
            _authService = authService;
        }

        /// <summary>
        /// Implement handle method, in IRequesthandler
        /// Pass the refresh-token recieved from the controller to the corresponsing service
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<ResponseDto> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
        {
            // Sending the refresh-token to the RefreshAuthToken method for processing
            return await _authService.RefreshAuthToken(request.RefreshToken);
        }
    }
}
