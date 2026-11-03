using Apps.Template.Api.AppDomain.Entities.Security;
using Apps.Template.Api.Business.Services.Interfaces.Security;
using Apps.Template.Api.Business.UseCases.Security.Operations.AssignOperationToUser;
using Moq;

namespace Apps.Template.Api.Tests.UseCases.Security.Operations.AssignOperationToUser
{
    /// <summary>Cubre alta, reactivación de lo borrado y baja lógica de una operación asignada.</summary>
    public class AssignOperationToUserInputPortTests
    {
        private readonly Mock<IUserPermissionService> _userPermissionService = new();
        private UserModuleOperationEntity? _saved;

        public AssignOperationToUserInputPortTests()
        {
            _userPermissionService.Setup(s => s.SaveUserModuleOperationAsync(It.IsAny<UserModuleOperationEntity>(), It.IsAny<CancellationToken>()))
                .Callback<UserModuleOperationEntity, CancellationToken>((e, _) => _saved = e)
                .Returns(Task.CompletedTask);
        }

        private AssignOperationToUserInputPort CreateInputPort() => new(_userPermissionService.Object);

        [Fact]
        public async Task Asignar_por_primera_vez_inserta_con_codigos_normalizados()
        {
            var output = await CreateInputPort().ExecuteAsync(new AssignOperationToUserInputDTO { UserId = 5, ModuleCode = "users", OperationCode = " create " });

            _userPermissionService.Verify(s => s.SaveUserModuleOperationAsync(It.IsAny<UserModuleOperationEntity>(), It.IsAny<CancellationToken>()), Times.Once);
            Assert.NotNull(_saved);
            Assert.Equal((0, "USERS", "CREATE", true), (_saved.Id, _saved.ModuleCode, _saved.OperationCode, _saved.IsActive));
            Assert.Equal("Operación asignada al usuario correctamente.", output.Message);
        }

        [Fact]
        public async Task Asignar_lo_que_estaba_borrado_reactiva_la_misma_fila()
        {
            var borrada = new UserModuleOperationEntity { Id = 40, UserId = 5, ModuleCode = "USERS", OperationCode = "CREATE", IsActive = false, IsDeleted = true };
            _userPermissionService.Setup(s => s.GetUserModuleOperationIncludingDeletedAsync(5, "USERS", "CREATE", It.IsAny<CancellationToken>())).ReturnsAsync(borrada);

            await CreateInputPort().ExecuteAsync(new AssignOperationToUserInputDTO { UserId = 5, ModuleCode = "USERS", OperationCode = "CREATE" });

            Assert.Same(borrada, _saved);
            Assert.True(borrada.IsActive && !borrada.IsDeleted);
        }

        [Fact]
        public async Task Quitar_hace_baja_logica()
        {
            var asignada = new UserModuleOperationEntity { Id = 40, UserId = 5, ModuleCode = "USERS", OperationCode = "CREATE", IsActive = true };
            _userPermissionService.Setup(s => s.GetUserModuleOperationIncludingDeletedAsync(5, "USERS", "CREATE", It.IsAny<CancellationToken>())).ReturnsAsync(asignada);

            var output = await CreateInputPort().ExecuteAsync(new AssignOperationToUserInputDTO { UserId = 5, ModuleCode = "USERS", OperationCode = "CREATE", Remove = true });

            Assert.Same(asignada, _saved);
            Assert.True(!asignada.IsActive && asignada.IsDeleted);
            Assert.Equal("Operación quitada al usuario correctamente.", output.Message);
        }
    }
}
