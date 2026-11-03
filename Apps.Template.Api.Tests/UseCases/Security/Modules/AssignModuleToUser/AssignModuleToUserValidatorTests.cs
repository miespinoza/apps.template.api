using Apps.Template.Api.Business.Services.Interfaces.Security;
using Apps.Template.Api.Business.UseCases.Security.Modules.AssignModuleToUser;
using Moq;

namespace Apps.Template.Api.Tests.UseCases.Security.Modules.AssignModuleToUser
{
    /// <summary>Cubre asignar y quitar pantallas: existencia y estado actual de la asignación.</summary>
    public class AssignModuleToUserValidatorTests
    {
        private readonly Mock<IUserService> _userService = new();
        private readonly Mock<IModuleService> _moduleService = new();
        private readonly Mock<IUserPermissionService> _userPermissionService = new();

        public AssignModuleToUserValidatorTests()
        {
            _userService.Setup(s => s.ExistsByIdAsync(5, It.IsAny<CancellationToken>())).ReturnsAsync(true);
            _moduleService.Setup(s => s.ExistsAsync("USERS", It.IsAny<CancellationToken>())).ReturnsAsync(true);
        }

        private AssignModuleToUserValidator CreateValidator() => new(_userService.Object, _moduleService.Object, _userPermissionService.Object);

        [Fact]
        public async Task Sin_campos_corta_sin_consultar_la_base()
        {
            var errors = await CreateValidator().ValidateAsync(new AssignModuleToUserInputDTO());

            Assert.Equal(["El usuario es requerido.", "El código del módulo es requerido."], errors);
            _userService.VerifyNoOtherCalls();
            _moduleService.VerifyNoOtherCalls();
            _userPermissionService.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Usuario_y_modulo_inexistentes_se_informan_sin_revisar_la_asignacion()
        {
            var errors = await CreateValidator().ValidateAsync(new AssignModuleToUserInputDTO { UserId = 8, ModuleCode = "NADA" });

            Assert.Equal(["El usuario indicado no existe o está inactivo.", "El módulo indicado no existe."], errors);
            _userPermissionService.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Asignar_lo_ya_asignado_se_rechaza()
        {
            _userPermissionService.Setup(s => s.IsModuleAssignedAsync(5, "USERS", It.IsAny<CancellationToken>())).ReturnsAsync(true);

            var errors = await CreateValidator().ValidateAsync(new AssignModuleToUserInputDTO { UserId = 5, ModuleCode = " users " });

            Assert.Equal(["El usuario ya tiene asignado este módulo."], errors);
        }

        [Fact]
        public async Task Quitar_lo_no_asignado_se_rechaza()
        {
            var errors = await CreateValidator().ValidateAsync(new AssignModuleToUserInputDTO { UserId = 5, ModuleCode = "USERS", Remove = true });

            Assert.Equal(["El usuario no tiene asignado este módulo, no hay nada que quitar."], errors);
        }

        [Theory]
        [InlineData(false, false)]
        [InlineData(true, true)]
        public async Task Asignar_lo_libre_o_quitar_lo_asignado_es_valido(bool remove, bool isAssigned)
        {
            _userPermissionService.Setup(s => s.IsModuleAssignedAsync(5, "USERS", It.IsAny<CancellationToken>())).ReturnsAsync(isAssigned);

            Assert.Empty(await CreateValidator().ValidateAsync(new AssignModuleToUserInputDTO { UserId = 5, ModuleCode = "USERS", Remove = remove }));
        }
    }
}
