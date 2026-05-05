using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using LibraryApp.Services.Interfaces;
using Microsoft.IdentityModel.Tokens;

namespace LibraryApp.Services
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _configuration;

        public TokenService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GenerateToken(User user)
        {
            // читаем настройки из appsettings.json
            string secretKey = _configuration["JwtSettings:SecretKey"];
            string issuer = _configuration["JwtSettings:Issuer"];
            string audience = _configuration["JwtSettings:Audience"];
            int expirationDays = int.Parse(_configuration["JwtSettings:ExpirationDays"]);


            List<Claim> claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()), // Id пользователя
                new Claim(ClaimTypes.Email, user.Email),                  // Email
                new Claim(ClaimTypes.Role, user.Role.ToString())          // Роль
            };

             
            SymmetricSecurityKey key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            SigningCredentials credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // собираем токен из всех частей
            JwtSecurityToken token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience, 
                claims: claims,
                expires: DateTime.UtcNow.AddDays(expirationDays),
                signingCredentials: credentials
            );

            // преобразуем объект токена в строку eyJhbGci...
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}