using Apps.Template.Api.AppDomain.Entities.Security;
using Apps.Template.Api.Security.Authentication;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;
using System.IdentityModel.Tokens.Jwt;

namespace Apps.Template.Api.Tests.Security
{
    /// <summary>Cubre el token emitido: vencimiento único, claims y que no viajen permisos.</summary>
    public class JwtTokenServiceTests
    {
        private static readonly DateTimeOffset Now = new(2026, 11, 3, 15, 0, 0, TimeSpan.Zero);

        private static JwtTokenService CreateService() => new(
            Options.Create(new JwtSettings
            {
                Issuer = "issuer",
                Audience = "audience",
                SecretKey = new string('k', JwtSettings.MinSecretKeyBytes),
                ExpirationMinutes = 30
            }),
            new FakeTimeProvider(Now));

        [Fact]
        public void El_vencimiento_informado_es_el_mismo_del_token()
        {
            var result = CreateService().CreateToken(new UserEntity { Id = 7, EmployeeId = 3, Username = "jperez" });

            var token = new JwtSecurityTokenHandler().ReadJwtToken(result.Token);

            Assert.Equal(Now.UtcDateTime.AddMinutes(30), result.ExpiresAt);
            Assert.Equal(result.ExpiresAt, token.ValidTo);
        }

        [Fact]
        public void Lleva_los_claims_del_usuario_y_ningun_permiso()
        {
            var result = CreateService().CreateToken(new UserEntity { Id = 7, EmployeeId = 3, Username = "jperez", IsDeveloper = false });

            var claims = new JwtSecurityTokenHandler().ReadJwtToken(result.Token).Claims.ToDictionary(c => c.Type, c => c.Value);

            Assert.Equal("7", claims[JwtClaims.UserId]);
            Assert.Equal("3", claims[JwtClaims.EmployeeId]);
            Assert.Equal("jperez", claims[JwtClaims.Username]);
            Assert.Equal("False", claims[JwtClaims.IsDeveloper]);
            Assert.DoesNotContain(claims.Keys, k => k.Contains("permission", StringComparison.OrdinalIgnoreCase));
        }
    }
}
