using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PoultryFarmAPI.Application.Commands.Auth;
using PoultryFarmAPI.Application.Dtos;

namespace PoultryFarmAPI.WebAPI.Controllers
{
    /// <summary>
    /// Authentication Controller with endpoints handling authentication processes
    /// Processes such as login and set-password
    /// </summary>

    [ApiController]
    [Route("api/auth")]
    public class AuthController : BaseController
    {
        // Http type the method is expected to process
        [HttpPost]
        // Login method that processes the login request 
        public async Task<ResponseDto> LoginUserAsync([FromBody] LoginCommand loginRequest)
        {
            //Passing the payload to the corresponsing service, vai MediatR, ISender method
            return await Mediator.Send(loginRequest);
        }

        // Http type it handles
        [HttpPost("set-password")]
        // Set Password method for setting passwords 
        public async Task<ResponseDto> SetPasswordAsync(SetPasswordCommand passwordRequest)
        {
            // Passing the payload to the corresponsing service, vai mediatR, Isender method
            return await Mediator.Send(passwordRequest);
        }

        // Http type it handles
        [HttpPost("refresh-token")]
        // Refreshes the access-token with refresh token that was passed
        public async Task<ResponseDto> RefreshTokenAsync(RefreshTokenCommand refreshToken)
        {
            //var refreshToken = Request.Cookies["refreshToken"];
            // Passing the payload to the corresponsing service
            return await Mediator.Send(refreshToken);
        }

        // The type of Http-action it accepts 
        [HttpPost("logout")]
        // Logouts out the user with refresh-token
        public async Task<ResponseDto> LogoutAsync()
        {
            // Retriving the refreshtoken from the Request-Header
            var refreshToken = Request.Cookies["refreshToken"];

            // Passing the payload to the corressponding service
            return await Mediator.Send(new LogoutCommand() { RefreshToken = refreshToken! });
        }
    }
}
