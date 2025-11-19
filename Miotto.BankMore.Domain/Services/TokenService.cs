using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Miotto.BankMore.Domain.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Miotto.BankMore.Domain.Services
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _config;

        public TokenService(IConfiguration config)
        {
            _config = config;
        }

        public string GenerateToken(Guid userId, Guid contaId)
        {
            var claims = new List<Claim>
            {
                new("userId", userId.ToString()),
                new("contaId", contaId.ToString())
            };

            var credentials = BuildCredentials();
            var tokenDescriptor = CreateSecurityToken(claims, credentials);
            return new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);
        }

        private JwtSecurityToken CreateSecurityToken(List<Claim> claims, SigningCredentials credentials)
        {
            return new JwtSecurityToken(
                _config["JwtSettings:Issuer"],
                _config["JwtSettings:Audience"],
                claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: credentials
            );
        }

        private SigningCredentials BuildCredentials()
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["JwtSettings:Key"]));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256Signature);
            return credentials;
        }
    }
}
