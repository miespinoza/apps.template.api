using Apps.Template.Api.Business.UseCases.Security.Authentication.Login;

namespace Apps.Template.Api.Tests.UseCases.Security.Authentication.Login
{
    /// <summary>Cubre los campos requeridos del login.</summary>
    public class LoginValidatorTests
    {
        [Fact]
        public async Task Sin_usuario_ni_contrasena_se_informan_ambos()
        {
            var errors = await new LoginValidator().ValidateAsync(new LoginInputDTO { Username = " ", Password = "" });

            Assert.Equal(["El usuario es requerido.", "La contraseña es requerida."], errors);
        }

        [Fact]
        public async Task Entrada_valida_no_tiene_errores()
        {
            Assert.Empty(await new LoginValidator().ValidateAsync(new LoginInputDTO { Username = "admin", Password = "x" }));
        }
    }
}
