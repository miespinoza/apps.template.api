using Apps.Template.Api.AppDomain.Entities.Security;
using Apps.Template.Api.Business.Services.Interfaces.Security.Authentication;
using Apps.Template.Api.Business.UseCases.Security.Authentication.Login;
using Apps.Template.Api.Common.Errors;
using Apps.Template.Api.Common.Exceptions;
using Apps.Template.Api.Security.Authentication;
using Moq;

namespace Apps.Template.Api.Tests.UseCases.Security.Authentication.Login
{
    /// <summary>Cubre las credenciales inválidas (mismo error en ambos casos) y la emisión del token.</summary>
    public class LoginInputPortTests
    {
        // Hash con costo mínimo para que el test sea rápido.
        private static readonly string PasswordHash = BCrypt.Net.BCrypt.HashPassword("Secreta123", workFactor: 4);

        private readonly Mock<IAuthService> _authService = new();
        private readonly Mock<IJwtTokenService> _jwtTokenService = new();

        private LoginInputPort CreateInputPort() => new(_authService.Object, _jwtTokenService.Object);

        private static UserEntity User() => new() { Id = 5, EmployeeId = 9, Username = "jperez", Credential = PasswordHash, IsActive = true };

        [Fact]
        public async Task Usuario_inexistente_da_credenciales_invalidas_sin_emitir_token()
        {
            var ex = await Assert.ThrowsAsync<BusinessException>(
                () => CreateInputPort().ExecuteAsync(new LoginInputDTO { Username = "nadie", Password = "Secreta123" }));

            Assert.Equal(ErrorCodes.InvalidCredentials, ex.Code);
            Assert.Equal("Usuario o contraseña incorrectos.", ex.Message);
            _jwtTokenService.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Contrasena_incorrecta_da_el_mismo_error()
        {
            _authService.Setup(s => s.GetActiveUserByUsernameAsync("jperez", It.IsAny<CancellationToken>())).ReturnsAsync(User());

            var ex = await Assert.ThrowsAsync<BusinessException>(
                () => CreateInputPort().ExecuteAsync(new LoginInputDTO { Username = "jperez", Password = "Otra123" }));

            Assert.Equal(ErrorCodes.InvalidCredentials, ex.Code);
            Assert.Equal("Usuario o contraseña incorrectos.", ex.Message);
            _jwtTokenService.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Credenciales_correctas_devuelven_el_token_y_su_vencimiento()
        {
            var expiresAt = new DateTime(2026, 11, 3, 16, 0, 0, DateTimeKind.Utc);
            _authService.Setup(s => s.GetActiveUserByUsernameAsync("jperez", It.IsAny<CancellationToken>())).ReturnsAsync(User());
            _jwtTokenService.Setup(s => s.CreateToken(It.Is<UserEntity>(u => u.Id == 5))).Returns(new JwtToken("token", expiresAt));

            var output = await CreateInputPort().ExecuteAsync(new LoginInputDTO { Username = " jperez ", Password = "Secreta123" });

            Assert.Equal("token", output.Token);
            Assert.Equal(expiresAt, output.ExpiresAt);
            Assert.Equal(5, output.UserId);
            Assert.Equal(9, output.EmployeeId);
        }
    }
}
