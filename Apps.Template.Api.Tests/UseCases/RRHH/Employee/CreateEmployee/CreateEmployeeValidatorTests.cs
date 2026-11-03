using Apps.Template.Api.Business.Services.Interfaces.RRHH.Employee;
using Apps.Template.Api.Business.UseCases.RRHH.Employee.CreateEmployee;
using Moq;

namespace Apps.Template.Api.Tests.UseCases.RRHH.Employee.CreateEmployee
{
    /// <summary>Cubre los campos del alta de colaborador y los duplicados de código y correo.</summary>
    public class CreateEmployeeValidatorTests
    {
        private readonly Mock<IEmployeeService> _employeeService = new();

        private CreateEmployeeValidator CreateValidator() => new(_employeeService.Object);

        private static CreateEmployeeInputDTO ValidInput() => new()
        {
            EmployeeCode = "EMP001",
            Fullname = "Juan Pérez",
            Email = "juan.perez@empresa.com"
        };

        [Fact]
        public async Task Sin_campos_corta_sin_consultar_la_base()
        {
            var errors = await CreateValidator().ValidateAsync(new CreateEmployeeInputDTO());

            Assert.Equal(
                [
                    "El código del colaborador es requerido.",
                    "El nombre del colaborador es requerido.",
                    "El correo del colaborador es requerido."
                ],
                errors);
            _employeeService.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData("sin-arroba")]
        [InlineData("juan@")]
        [InlineData("Juan <juan@empresa.com>")]
        public async Task Correo_con_formato_invalido_se_rechaza(string email)
        {
            var input = ValidInput();
            input.Email = email;

            var errors = await CreateValidator().ValidateAsync(input);

            Assert.Equal(["El correo del colaborador no tiene un formato válido. Revisa que tenga la forma nombre@dominio.com."], errors);
            _employeeService.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Codigo_en_el_maximo_es_valido_y_uno_mas_se_rechaza()
        {
            var input = ValidInput();
            input.EmployeeCode = new string('A', CreateEmployeeValidator.MaxCodeLength);
            Assert.Empty(await CreateValidator().ValidateAsync(input));

            input.EmployeeCode = new string('A', CreateEmployeeValidator.MaxCodeLength + 1);
            Assert.Equal(["El código del colaborador no puede tener más de 50 caracteres."], await CreateValidator().ValidateAsync(input));
        }

        [Fact]
        public async Task Codigo_y_correo_duplicados_se_informan_juntos()
        {
            _employeeService.Setup(s => s.ExistsByCodeAsync("EMP001", It.IsAny<CancellationToken>())).ReturnsAsync(true);
            _employeeService.Setup(s => s.ExistsByEmailAsync("juan.perez@empresa.com", It.IsAny<CancellationToken>())).ReturnsAsync(true);

            var errors = await CreateValidator().ValidateAsync(ValidInput());

            Assert.Equal(
                [
                    "Ya existe un colaborador con el código EMP001. Usa otro código.",
                    "Ya existe un colaborador con el correo juan.perez@empresa.com. Usa otro correo."
                ],
                errors);
        }

        [Fact]
        public async Task Compara_los_duplicados_sin_espacios()
        {
            var input = ValidInput();
            input.EmployeeCode = "  EMP001 ";

            await CreateValidator().ValidateAsync(input);

            _employeeService.Verify(s => s.ExistsByCodeAsync("EMP001", It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Entrada_valida_no_tiene_errores()
        {
            Assert.Empty(await CreateValidator().ValidateAsync(ValidInput()));
        }
    }
}
