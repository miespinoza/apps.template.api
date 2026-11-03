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
        private readonly TimeProvider _timeProvider;

        public JwtTokenService(IOptions<JwtSettings> settings, TimeProvider timeProvider)
        {
            _settings = settings.Value;
            _timeProvider = timeProvider;
        }

        public JwtToken CreateToken(UserEntity user)
        {
            var now = _timeProvider.GetUtcNow().UtcDateTime;
            var expiresAt = now.AddMinutes(_settings.ExpirationMinutes);

            // Los permisos NO viajan en el token: se consultan en cada request, así quitar un permiso
            // o desactivar al usuario surte efecto sin esperar a que el token venza.
            var claims = new List<Claim>
            {
                new(JwtClaims.UserId, user.Id.ToString()),
                new(JwtClaims.EmployeeId, user.EmployeeId.ToString()),
                new(JwtClaims.Username, user.Username),
                new(JwtClaims.IsDeveloper, user.IsDeveloper.ToString())
            };

            var credentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.SecretKey)),
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _settings.Issuer,
                audience: _settings.Audience,
                claims: claims,
                notBefore: now,
                expires: expiresAt,
                signingCredentials: credentials);

            return new JwtToken(new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
        }
    }
}
