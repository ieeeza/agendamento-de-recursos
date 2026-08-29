using authAPI.Funcionario;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace authAPI.Jwt
{
    public class JwtService(IConfiguration configuration)
    {
        public string GerarWebToken(FuncionarioModel funcionario)
        {
            string secretKey = configuration["Jwt:Key"]!;

            SymmetricSecurityKey securityKey = new(Encoding.UTF8.GetBytes(secretKey));
            SigningCredentials credentials = new(securityKey, SecurityAlgorithms.HmacSha256);

            SecurityTokenDescriptor tokenDescriptor = new()
            {
                Subject = new ClaimsIdentity(
                [
                    new Claim(ClaimTypes.NameIdentifier, funcionario.Id.ToString()),
                    new Claim(ClaimTypes.Name, funcionario.Name),
                ]),
                Expires = DateTime.UtcNow.AddMinutes(configuration.GetValue<int>("Jwt:ExpireMinutes")),
                SigningCredentials = credentials,
                Issuer = configuration["Jwt:Issuer"],
                Audience = configuration["Jwt:Audience"]
            };

            JsonWebTokenHandler tokenHandler = new();

            string token = tokenHandler.CreateToken(tokenDescriptor);

            return token;
        }

        public string GerarRefreshToken()
        {
            byte[] bytes = RandomNumberGenerator.GetBytes(64);
            return Convert.ToBase64String(bytes);
        }

        public string GerarHashToken(string token)
        {
            byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(token));
            return Convert.ToHexString(hash);
        }

        public int GetExpiresInSeconds()
        {
            return configuration.GetValue<int>("Jwt:ExpireMinutes") * 60;
        }

        public DateTime GetRefreshTokenExpiration()
        {
            return DateTime.UtcNow.AddDays(configuration.GetValue<int>("Jwt:RefreshTokenExpireDays"));
        }
    }
}