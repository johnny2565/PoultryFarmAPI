using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using PoultryFarmAPI.Application.Utils;
using PoultryFarmAPI.Domain.Entities;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace PoultryFarmAPI.Application.Securities
{
    public class TokenGenerationHandler : ITokenHandler
    {
        private readonly JWTOptions _options;
        public TokenGenerationHandler(IOptions<JWTOptions> options) 
        {
            _options = options.Value;
        }

        public string GenerateToken(Credential credentials)
        {
            var claims = new List<Claim> 
            {
               new Claim(ClaimTypes.NameIdentifier, credentials.Id.ToString()),
               new Claim(ClaimTypes.Email, credentials.Email),
               new Claim(ClaimTypes.Role, credentials.Role)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.SecretKey!));
            var creds = new SigningCredentials(key,SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken 
            (
                signingCredentials: creds,
                issuer: _options.Issuer,
                audience: _options.Audience,
                claims:claims,
                expires: DateTime.UtcNow.AddMinutes(15)
            );
            return new JwtSecurityTokenHandler().WriteToken(token).ToString();
        }
    }
}
