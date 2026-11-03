using Apps.Template.Api.AppDomain.Entities.Security;
using Apps.Template.Api.Business.Services.Interfaces.Security;
using Apps.Template.Api.Business.UseCases.Security.Modules.AssignModuleToUser;
using Moq;

namespace Apps.Template.Api.Tests.UseCases.Security.Modules.AssignModuleToUser
{
    /// <summary>
    /// Cubre la reactivación de una asignación borrada (antes chocaba con el índice único) y que quitar
    /// la pantalla quita también sus operaciones en la misma transacción.
    /// </summary>
    public class AssignModuleToUserInputPortTests
    {
        private readonly Mock<IUserPermissionService> _userPermissionService = new();
        private UserModuleEntity? _savedModule;
        private List<UserModuleOperationEntity> _savedOperations = [];

        public AssignModuleToUserInputPortTests()
        {
            _userPermissionService.Setup(s => s.SaveUserModuleAsync(It.IsAny<UserModuleEntity>(), It.IsAny<IReadOnlyCollection<UserModuleOperationEntity>>(), It.IsAny<CancellationToken>()))
                .Callback<UserModuleEntity, IReadOnlyCollection<UserModuleOperationEntity>, CancellationToken>((m, ops, _) =>
                {
                    _savedModule = m;
                    _savedOperations = [.. ops];
                })
                .Returns(Task.CompletedTask);
        }

        private AssignModuleToUserInputPort CreateInputPort() => new(_userPermissionService.Object);

        [Fact]
        public async Task Asignar_por_primera_vez_inserta_una_fila_activa()
        {
            var output = await CreateInputPort().ExecuteAsync(new AssignModuleToUserInputDTO { UserId = 5, ModuleCode = " users " });

            _userPermissionService.Verify(s => s.SaveUserModuleAsync(It.IsAny<UserModuleEntity>(), It.IsAny<IReadOnlyCollection<UserModuleOperationEntity>>(), It.IsAny<CancellationToken>()), Times.Once);
            Assert.NotNull(_savedModule);
            Assert.Equal(0, _savedModule.Id);
            Assert.Equal("USERS", _savedModule.ModuleCode);
            Assert.True(_savedModule.IsActive);
            Assert.Empty(_savedOperations);
            Assert.Equal("Módulo asignado al usuario correctamente.", output.Message);
        }

        [Fact]
        public async Task Asignar_lo_que_estaba_borrado_reactiva_la_misma_fila()
        {
            var borrada = new UserModuleEntity { Id = 30, UserId = 5, ModuleCode = "USERS", IsActive = false, IsDeleted = true };
            _userPermissionService.Setup(s => s.GetUserModuleIncludingDeletedAsync(5, "USERS", It.IsAny<CancellationToken>())).ReturnsAsync(borrada);

            await CreateInputPort().ExecuteAsync(new AssignModuleToUserInputDTO { UserId = 5, ModuleCode = "USERS" });

            Assert.Same(borrada, _savedModule);
            Assert.True(borrada.IsActive && !borrada.IsDeleted);
        }

        [Fact]
        public async Task Quitar_la_pantalla_quita_sus_operaciones_en_la_misma_llamada()
        {
            var asignada = new UserModuleEntity { Id = 30, UserId = 5, ModuleCode = "USERS", IsActive = true };
            var crear = new UserModuleOperationEntity { Id = 1, UserId = 5, ModuleCode = "USERS", OperationCode = "CREATE", IsActive = true };
            var editar = new UserModuleOperationEntity { Id = 2, UserId = 5, ModuleCode = "USERS", OperationCode = "EDIT", IsActive = true };
            _userPermissionService.Setup(s => s.GetUserModuleIncludingDeletedAsync(5, "USERS", It.IsAny<CancellationToken>())).ReturnsAsync(asignada);
            _userPermissionService.Setup(s => s.GetActiveUserModuleOperationsAsync(5, "USERS", It.IsAny<CancellationToken>())).ReturnsAsync([crear, editar]);

            var output = await CreateInputPort().ExecuteAsync(new AssignModuleToUserInputDTO { UserId = 5, ModuleCode = "USERS", Remove = true });

            _userPermissionService.Verify(s => s.SaveUserModuleAsync(It.IsAny<UserModuleEntity>(), It.IsAny<IReadOnlyCollection<UserModuleOperationEntity>>(), It.IsAny<CancellationToken>()), Times.Once);
            Assert.True(!asignada.IsActive && asignada.IsDeleted);
            Assert.Equal([crear, editar], _savedOperations);
            Assert.All(_savedOperations, x => Assert.True(!x.IsActive && x.IsDeleted));
            Assert.False(output.IsActive);
            Assert.Equal("Módulo quitado al usuario correctamente.", output.Message);
        }
    }
}
