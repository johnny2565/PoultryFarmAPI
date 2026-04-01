using MediatR;
using PoultryFarmAPI.Application.Commands.Auth;
using PoultryFarmAPI.Application.Dtos;
using PoultryFarmAPI.Application.Services.Auth;

namespace PoultryFarmAPI.Application.Handlers.CommandHandler.Auth
{
    /// <summary>
    /// Command handler used for handling user login operation
    /// Implement MediatR IRequestHandler for LoginCommand
    /// </summary>
    public class LoginCommandHandler : IRequestHandler<LoginCommand, ResponseDto>
    {
        //Authentication Service Interface, that is used to process login operations
        private readonly IAuthService _authService;

        /// <summary>
        /// Constructor used for dependency injection of IAnuthService
        /// The service is assigned to a private field that used in this handler
        /// </summary>
        /// <param name="authService"></param>
        public LoginCommandHandler(IAuthService authService) 
        {
            //Injected service used to perform login operation
            _authService = authService;
        }

        /// <summary>
        /// The Handle method is used to process the LoginCommand request
        /// The method calls the AuthService to login the user
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<ResponseDto> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            // User credentials are passed to login method
            return await _authService.LoginAuthAsync(request.LoginRequest!);
        }
    }
}
