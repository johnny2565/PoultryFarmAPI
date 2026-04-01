using Microsoft.EntityFrameworkCore;
using PoultryFarmAPI.Application.Dtos;
using PoultryFarmAPI.Application.Securities;
using PoultryFarmAPI.Domain.Entities;
using PoultryFarmAPI.Infrastructure.Data;


namespace PoultryFarmAPI.Application.Services.Auth
{
    /// <summary>
    /// Service responsible for authentication operations 
    /// such as Login, Logout, token generation and token refresh
    /// </summary>
    public class AuthService : IAuthService
    {
        // Database context used for acessing staff records during authentication
        private readonly AppDbContext _dbContext;

        // Token handler responsible for generating JWT access token  
        private readonly ITokenHandler _tokenHandler;

        // Standard response object returned by authentication methods
        private ResponseDto _response;

        /// <summary>
        /// Constructor used for dependency injection.
        /// Initializes required services for authentication operations.
        /// </summary>
        /// <param name="dbContext"></param>
        /// <param name="tokenHandler"></param>
        public AuthService(AppDbContext dbContext, ITokenHandler tokenHandler) 
        {
            _dbContext = dbContext;
            _tokenHandler = tokenHandler;
            
            //Initialize default response object
            _response = new ResponseDto();
        }

        /// <summary>
        /// Generate authentication token for users
        /// Returns both an access and refresh token 
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public string GenerateAuthTokenAsyc(Credential credential)
        {
            //JWT access token used for API authentication
            return _tokenHandler.GenerateToken(credential);
        }


        /// <summary>
        /// Authenticate a user using login credentials.
        /// Validate the credentials and returns authentication tokens.
        /// </summary>
        /// <param name="loginCreds"></param>
        /// <returns></returns>
        public async Task<ResponseDto> LoginAuthAsync(LoginRequestDto loginCreds)
        {
            try
            {
                // Check for a user with email from the requset payload 
                var result = await _dbContext.Credentials.FirstOrDefaultAsync(x=>x.Email == loginCreds.Email);

                // Get user-role from user relation
                var role = await _dbContext.Users.Where(x => x.Email == loginCreds.Email)
                                                 .Select(x => x.Role)
                                                 .FirstOrDefaultAsync();
                
                //Verifying the status of the query.
                //If NULL a failed response is returned
                if (result == null) 
                {
                    _response.Message = "User does not exist";
                    _response.Success = false;
                    return _response;
                }

                //Comparing the password from the request, with the hashpassword in the database
                if(!BCrypt.Net.BCrypt.Verify(loginCreds.Password, result.HashPassword))
                {
                    _response.Message = "Incoorrect username or password";
                    _response.Success = false;
                    return _response;
                }

                //Assigning user role
                result.Role = role!;

                //Generate Access Token for Client
                var token = GenerateAuthTokenAsyc(result);

                //Generate Refresh Token for Client
                var refreshToken = Guid.NewGuid().ToString();
                //Generating Authentication Response
                var loginResponse = new LoginResponseDto 
                { 
                    //Access token for API Authenctication
                    AccessToken =  token,

                    //Refresh token used to obtain new access token
                    RefreshToken = refreshToken
                    
                };

                //Update Records in database
                
                //Assigning the refreshtoken to the column
                result.RefreshToken = refreshToken;

                //Assigning new expiry time
                result.ExpiryTime = DateTime.UtcNow.AddMinutes(15);

                //Updates the credentials 
                _dbContext.Credentials.Update(result);

                //Saving changes to database
                await _dbContext.SaveChangesAsync();


                //Return success response
                _response.Result = loginResponse;
                _response.Message = "Login was successful";

            }
            catch (Exception ex) 
            {
                //Catches errors, exception and returns a failed response 
                _response.Message = ex.Message;
                _response.Success = false;
            }

            return _response;
        }

        /// <summary>
        /// Logs a user out of the system
        /// Typically implemented by invalidating the refreshtoken
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<ResponseDto> LogoutAsync(string token)
        {
            // Exception handling for logout process
            try
            {
                // Checking for token in database
                var result = await _dbContext.Credentials.FirstOrDefaultAsync(x=>x.RefreshToken == token);
                
                // The block of code returns a failure response, if record doesn't exist
                if(result == null)
                {
                    _response.Message = "User not logged in";
                    _response.Success = false;
                    return _response;
                }

                // Removing the logincredentials, from the database using the operation process
                result.RefreshToken = "";
                
                // Updating changes
                _dbContext.Credentials.Update(result);

                // Saving and the changes made to database 
                await _dbContext.SaveChangesAsync();
            }
            catch (Exception ex) 
            {
                // Catches exceptions and returns failure result
                _response.Message = ex.Message;
                _response.Success = false;
            }

            return _response;
        }

        /// <summary>
        /// Generates new access-token using valid refresh-token
        /// Saves refresh-token to database and return access-token to the client
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<ResponseDto> RefreshAuthToken(string token)
        {
            try
            {
                // Checking for token existence in database
                var result = await _dbContext.Credentials.FirstOrDefaultAsync(x => x.RefreshToken == token);

                // Verifying if result NULL and return a failed response
                if(result == null)
                {
                    _response.Message = "Invalid token / User is logged out";
                    _response.Success = false;
                    return _response;
                }

                // JWT for API authentication
                var accessToken = GenerateAuthTokenAsyc(result);

                // Refresh for renewal of expired access-token
                var refreshToken = Guid.NewGuid().ToString();

                // Response returned to the client, containing new access-token and refresh-token
                var newTokens = new LoginResponseDto { AccessToken = accessToken, RefreshToken = refreshToken };
                
                // Assigning new value for the refresh-token 
                result.RefreshToken = refreshToken;

                // Assigning new value for the last seen column
                result.UpdatedAt = DateTime.UtcNow;

                // Updating changes
                _dbContext.Credentials.Update(result);

                // Saving the updated changes
                await _dbContext.SaveChangesAsync();

                //Assigning the new tokens to the Result property of the response
                _response.Result = newTokens;
            }
            catch (Exception ex) 
            {
                //Catches the exceptions and returns a failed response
                _response.Success = false;
                _response.Message = ex.Message;
            }

            return _response;
        }

        /// <summary>
        /// Sets user password and generates the hash-version of the password, for valid purposes 
        /// Saves updated credentials to the database
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseDto> SetPasswordAsyc(SetPasswordDto request)
        {
            try
            {
                // Email payload validation
                if (request.Email.Trim().Length == 0)
                {
                    _response.Success = false;
                    _response.Message = "Email can't be empty";
                    return _response;
                }

                // Checking if user exists 
                var result = await _dbContext.Credentials.FirstOrDefaultAsync(x => x.Email == request.Email.Trim());
                
                // verifying if result is NULL, which returns a failed response
                if(result == null)
                {
                    _response.Success = false;
                    _response.Message = "User doesn't exist";
                    return _response;
                }

                if(
                    string.IsNullOrEmpty(request.Password.Trim()) 
                    && string.IsNullOrEmpty(request.RetypePassword.Trim())
                 )
                {
                    _response.Success = false;
                    _response.Message = "Passowrds can not be null or empty";
                    return _response;
                }

                if (request.Password.Trim() != request.RetypePassword.Trim())
                {
                    _response.Success = false;
                    _response.Message = "Passowrds do not match";
                    return _response;
                }

                // Assigning new value to Password 
                result.Password = request.Password;

                // Assigning new value to Hashpassword
                result.HashPassword = BCrypt.Net.BCrypt.HashPassword(request.Password);

                //Assigning new value for last-updated column
                result.UpdatedAt = DateTime.UtcNow;

                // Updating values
                _dbContext.Credentials.Update(result);

                // Saving changes to database
                await _dbContext.SaveChangesAsync();

                _response.Message = "New passowrd was successfully set";

            }
            catch(Exception ex)
            {
                //Catches error and returns failed response with details
                _response.Success = false;
                _response.Message = ex.Message;
            }

            return _response;
        }

        //public async Task<ResponseDto> CheckRefreshAuthTokenValidityAsync(string token)
        //{
            
        //    try
        //    {
        //        // Checking for token existence in database
        //        var result = await _dbContext.Credentials.FirstOrDefaultAsync(x => x.RefreshToken == token);

        //        // Verifying if result NULL and return a failed response
        //        if (result == null)
        //        {
        //            _response.Message = "Invalid token / User is logged out";
        //            _response.Success = false;
                   
        //        }


        //        if (result.ExpiryTime <= DateTime.UtcNow)
        //        {
        //            _response.Message = "Token has expired";
        //            _response.Success = false;
        //        }

        //        return 1;
        //    }
        //    catch (Exception ex)
        //    {
        //        _response.Success = false;
        //        _response.Message = ex.Message;
        //    }
        //}
    }
}
