using Apps.Template.Api.Business.Services.Interfaces.RRHH.Employee;
using Apps.Template.Api.Business.Services.Interfaces.Security;
using Apps.Template.Api.Business.UseCases.Security.Authentication.CreateUser;
using Moq;

namespace Apps.Template.Api.Tests.UseCases.Security.Authentication.CreateUser
{
    /// <summary>Cubre los campos del alta de usuario, la política de contraseña y los duplicados.</summary>
    public class CreateUserValidatorTests
    {
        private readonly Mock<IUserService> _userService = new();
        private readonly Mock<IEmployeeService> _employeeService = new();

        public CreateUserValidatorTests()
        {
            _employeeService.Setup(s => s.ExistsByIdAsync(3, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        }

        private CreateUserValidator CreateValidator() => new(_userService.Object, _employeeService.Object);

        private static CreateUserInputDTO ValidInput() => new() { EmployeeId = 3, Username = "jperez", Password = "Secreta123" };

        [Fact]
        public async Task Sin_campos_corta_sin_consultar_la_base()
        {
            var errors = await CreateValidator().ValidateAsync(new CreateUserInputDTO());

            Assert.Equal(["El colaborador es requerido.", "El nombre de usuario es requerido.", "La contraseña es requerida."], errors);
            _userService.VerifyNoOtherCalls();
            _employeeService.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData("Corta1")]
        [InlineData("SoloLetrasLargas")]
        [InlineData("1234567890")]
        public async Task Contrasena_debil_se_rechaza(string password)
        {
            var input = ValidInput();
            input.Password = password;

            var errors = await CreateValidator().ValidateAsync(input);

            Assert.Single(errors);
            Assert.StartsWith("La contraseña debe", errors[0]);
            _userService.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Contrasena_de_8_caracteres_es_el_minimo_valido()
        {
            var input = ValidInput();
            input.Password = "Abcdef12";

            Assert.Empty(await CreateValidator().ValidateAsync(input));
        }

        [Fact]
        public async Task Usuario_con_espacios_se_rechaza()
        {
            var input = ValidInput();
            input.Username = "juan perez";

            Assert.Equal(["El nombre de usuario no puede tener espacios."], await CreateValidator().ValidateAsync(input));
        }

        [Fact]
        public async Task Colaborador_inexistente_corta_antes_de_revisar_duplicados()
        {
            _employeeService.Setup(s => s.ExistsByIdAsync(3, It.IsAny<CancellationToken>())).ReturnsAsync(false);

            var errors = await CreateValidator().ValidateAsync(ValidInput());

            Assert.Equal(["El colaborador indicado no existe."], errors);
            _userService.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Colaborador_con_usuario_y_nombre_en_uso_se_informan_juntos()
        {
            _userService.Setup(s => s.ExistsByEmployeeIdAsync(3, It.IsAny<CancellationToken>())).ReturnsAsync(true);
            _userService.Setup(s => s.ExistsByUsernameAsync("jperez", It.IsAny<CancellationToken>())).ReturnsAsync(true);

            var errors = await CreateValidator().ValidateAsync(ValidInput());

            Assert.Equal(
                [
                    "El colaborador ya tiene un usuario. Cada colaborador puede tener un solo usuario.",
                    "El nombre de usuario jperez ya está en uso. Elige otro."
                ],
                errors);
        }

        [Fact]
        public async Task Entrada_valida_no_tiene_errores()
        {
            Assert.Empty(await CreateValidator().ValidateAsync(ValidInput()));
        }
    }
}
