using Apps.Template.Api.Business.Services.Interfaces.Security;
using Apps.Template.Api.Business.UseCases.Security.Operations.AssignOperationToUser;
using Moq;

namespace Apps.Template.Api.Tests.UseCases.Security.Operations.AssignOperationToUser
{
    /// <summary>Cubre asignar y quitar operaciones: existencia, par del catálogo, pantalla previa y estado.</summary>
    public class AssignOperationToUserValidatorTests
    {
        private readonly Mock<IUserService> _userService = new();
        private readonly Mock<IModuleService> _moduleService = new();
        private readonly Mock<IOperationService> _operationService = new();
        private readonly Mock<IModuleOperationService> _moduleOperationService = new();
        private readonly Mock<IUserPermissionService> _userPermissionService = new();

        public AssignOperationToUserValidatorTests()
        {
            _userService.Setup(s => s.ExistsByIdAsync(5, It.IsAny<CancellationToken>())).ReturnsAsync(true);
            _moduleService.Setup(s => s.ExistsAsync("USERS", It.IsAny<CancellationToken>())).ReturnsAsync(true);
            _operationService.Setup(s => s.ExistsAsync("CREATE", It.IsAny<CancellationToken>())).ReturnsAsync(true);
            _moduleOperationService.Setup(s => s.ExistsActiveAsync("USERS", "CREATE", It.IsAny<CancellationToken>())).ReturnsAsync(true);
            _userPermissionService.Setup(s => s.IsModuleAssignedAsync(5, "USERS", It.IsAny<CancellationToken>())).ReturnsAsync(true);
        }

        private AssignOperationToUserValidator CreateValidator() => new(
            _userService.Object, _moduleService.Object, _operationService.Object, _moduleOperationService.Object, _userPermissionService.Object);

        private static AssignOperationToUserInputDTO Input(bool remove = false) =>
            new() { UserId = 5, ModuleCode = " users ", OperationCode = "create", Remove = remove };

        [Fact]
        public async Task Sin_campos_corta_sin_consultar_la_base()
        {
            var errors = await CreateValidator().ValidateAsync(new AssignOperationToUserInputDTO());

            Assert.Equal(["El usuario es requerido.", "El código del módulo es requerido.", "El código de la operación es requerido."], errors);
            _userService.VerifyNoOtherCalls();
            _moduleService.VerifyNoOtherCalls();
            _operationService.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Operacion_que_no_pertenece_al_modulo_se_rechaza()
        {
            _moduleOperationService.Setup(s => s.ExistsActiveAsync("USERS", "CREATE", It.IsAny<CancellationToken>())).ReturnsAsync(false);

            var errors = await CreateValidator().ValidateAsync(Input());

            Assert.Equal(["La operación CREATE no pertenece al módulo USERS. Agrégala primero al módulo."], errors);
        }

        [Fact]
        public async Task Sin_la_pantalla_asignada_se_rechaza()
        {
            _userPermissionService.Setup(s => s.IsModuleAssignedAsync(5, "USERS", It.IsAny<CancellationToken>())).ReturnsAsync(false);

            var errors = await CreateValidator().ValidateAsync(Input());

            Assert.Equal(["El usuario no tiene asignado el módulo. Asigna primero el módulo y después sus operaciones."], errors);
        }

        [Fact]
        public async Task Asignar_lo_ya_asignado_se_rechaza()
        {
            _userPermissionService.Setup(s => s.IsOperationAssignedAsync(5, "USERS", "CREATE", It.IsAny<CancellationToken>())).ReturnsAsync(true);

            Assert.Equal(["El usuario ya tiene asignada esta operación."], await CreateValidator().ValidateAsync(Input()));
        }

        [Fact]
        public async Task Quitar_lo_no_asignado_se_rechaza()
        {
            Assert.Equal(["El usuario no tiene asignada esta operación, no hay nada que quitar."], await CreateValidator().ValidateAsync(Input(remove: true)));
        }

        [Fact]
        public async Task Quitar_no_exige_par_ni_pantalla_vigentes()
        {
            // Debe poder limpiarse una asignación aunque el catálogo ya no tenga el par.
            _moduleOperationService.Setup(s => s.ExistsActiveAsync("USERS", "CREATE", It.IsAny<CancellationToken>())).ReturnsAsync(false);
            _userPermissionService.Setup(s => s.IsOperationAssignedAsync(5, "USERS", "CREATE", It.IsAny<CancellationToken>())).ReturnsAsync(true);

            Assert.Empty(await CreateValidator().ValidateAsync(Input(remove: true)));
            _moduleOperationService.Verify(s => s.ExistsActiveAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task Entrada_valida_no_tiene_errores()
        {
            Assert.Empty(await CreateValidator().ValidateAsync(Input()));
        }
    }
}
