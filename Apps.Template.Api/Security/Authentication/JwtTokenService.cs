using Apps.Template.Api.AppDomain.Entities.Security;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Apps.Template.Api.Security.Authentication
{
    public class JwtTokenService : IJwtTokenService
    {
        private readonly JwtSettings _settings;

        public JwtTokenService(IOptions<JwtSettings> settings)
        {
            _settings = settings.Value;
        }

        public DateTime GetJwtExpiration()
        {
            return DateTime.UtcNow.AddMinutes(_settings.ExpirationMinutes);
        }

        public string GetJwtToken(UserEntity user)
        {
            var claims = new List<Claim>
        {
            new Claim(JwtClaims.UserId, user.Id.ToString()),
            new Claim(JwtClaims.EmployeeId, user.EmployeeId.ToString()),
            new Claim(JwtClaims.Username, user.Username),
            new Claim(JwtClaims.IsDeveloper, user.IsDeveloper.ToString())
        };

            var securityKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_settings.SecretKey));

            var credentials = new SigningCredentials(
                securityKey,
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _settings.Issuer,
                audience: _settings.Audience,
                claims: claims,
                expires: GetJwtExpiration(),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
