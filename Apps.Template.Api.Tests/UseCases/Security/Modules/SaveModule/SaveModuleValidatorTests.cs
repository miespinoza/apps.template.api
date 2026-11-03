using Apps.Template.Api.AppDomain.Entities.Security;
using Apps.Template.Api.Business.Services.Interfaces.Security;
using Apps.Template.Api.Business.UseCases.Security.Modules.SaveModule;
using Moq;

namespace Apps.Template.Api.Tests.UseCases.Security.Modules.SaveModule
{
    /// <summary>Cubre alta y edición de módulos: campos, duplicados, padre, ciclos y operaciones desconocidas.</summary>
    public class SaveModuleValidatorTests
    {
        private readonly Mock<IModuleService> _moduleService = new();
        private readonly Mock<IOperationService> _operationService = new();

        public SaveModuleValidatorTests()
        {
            _operationService.Setup(s => s.GetActiveByCodesAsync(It.IsAny<IReadOnlyCollection<string>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync([new OperationEntity { Code = "CREATE" }, new OperationEntity { Code = "EDIT" }]);
        }

        private SaveModuleValidator CreateValidator() => new(_moduleService.Object, _operationService.Object);

        private static SaveModuleInputDTO ValidInput() => new()
        {
            Code = "customers",
            Name = "Clientes",
            Title = "Clientes",
            Type = "MENU",
            OperationCodes = ["create", "EDIT"]
        };

        [Fact]
        public async Task Sin_campos_corta_sin_consultar_la_base()
        {
            var errors = await CreateValidator().ValidateAsync(new SaveModuleInputDTO { Order = -1 });

            Assert.Equal(
                [
                    "El código del módulo es requerido.",
                    "El nombre del módulo es requerido.",
                    "El título del módulo es requerido.",
                    "El tipo del módulo es requerido.",
                    "El orden no puede ser menor a cero."
                ],
                errors);
            _moduleService.VerifyNoOtherCalls();
            _operationService.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Modulo_padre_de_si_mismo_se_rechaza_sin_consultar_la_base()
        {
            var input = ValidInput();
            input.ParentCode = " CUSTOMERS ";

            Assert.Equal(["El módulo no puede ser padre de sí mismo."], await CreateValidator().ValidateAsync(input));
            _moduleService.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Alta_con_codigo_existente_se_rechaza()
        {
            _moduleService.Setup(s => s.ExistsByCodeAsync("CUSTOMERS", null, It.IsAny<CancellationToken>())).ReturnsAsync(true);

            Assert.Equal(["Ya existe un módulo con el código CUSTOMERS."], await CreateValidator().ValidateAsync(ValidInput()));
        }

        [Fact]
        public async Task Padre_inexistente_se_rechaza()
        {
            var input = ValidInput();
            input.ParentCode = "config";

            Assert.Equal(["El módulo padre indicado no existe."], await CreateValidator().ValidateAsync(input));
        }

        [Fact]
        public async Task Edicion_con_un_descendiente_como_padre_se_rechaza()
        {
            _moduleService.Setup(s => s.GetByIdAsync(4, It.IsAny<CancellationToken>())).ReturnsAsync(new ModuleEntity { Id = 4, Code = "CUSTOMERS" });
            _moduleService.Setup(s => s.ExistsAsync("CUSTOMERS_DETAIL", It.IsAny<CancellationToken>())).ReturnsAsync(true);
            _moduleService.Setup(s => s.CreatesCycleAsync("CUSTOMERS", "CUSTOMERS_DETAIL", It.IsAny<CancellationToken>())).ReturnsAsync(true);

            var input = ValidInput();
            input.Id = 4;
            input.ParentCode = "customers_detail";

            Assert.Equal(["El módulo padre no puede ser uno de los submódulos de este módulo."], await CreateValidator().ValidateAsync(input));
        }

        [Fact]
        public async Task Edicion_no_puede_cambiar_el_codigo()
        {
            _moduleService.Setup(s => s.GetByIdAsync(4, It.IsAny<CancellationToken>())).ReturnsAsync(new ModuleEntity { Id = 4, Code = "CLIENTS" });

            var input = ValidInput();
            input.Id = 4;

            Assert.Equal(
                ["El código de un módulo no se puede cambiar. Crea un módulo nuevo si necesitas otro código."],
                await CreateValidator().ValidateAsync(input));
        }

        [Fact]
        public async Task Operaciones_desconocidas_se_listan_en_el_mensaje()
        {
            var input = ValidInput();
            input.OperationCodes = ["create", "approve", "download"];

            Assert.Equal(
                ["Estas operaciones no existen o están inactivas: APPROVE, DOWNLOAD. Revisa el catálogo de operaciones."],
                await CreateValidator().ValidateAsync(input));
        }

        [Fact]
        public async Task Entrada_valida_no_tiene_errores()
        {
            Assert.Empty(await CreateValidator().ValidateAsync(ValidInput()));
        }
    }
}
