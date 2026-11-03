using Apps.Template.Api.AppDomain.Entities.Security;
using Apps.Template.Api.Business.Services.Interfaces.Security;
using Apps.Template.Api.Business.UseCases.Security.Modules.SaveModule;
using Apps.Template.Api.Common.Exceptions;
using Moq;

namespace Apps.Template.Api.Tests.UseCases.Security.Modules.SaveModule
{
    /// <summary>
    /// Cubre que el módulo y los cambios de sus operaciones se guardan en UNA llamada, y que los pares
    /// borrados se reactivan en lugar de duplicarse (índice único ModuleCode + OperationCode).
    /// </summary>
    public class SaveModuleInputPortTests
    {
        private readonly Mock<IModuleService> _moduleService = new();
        private ModuleEntity? _savedModule;
        private List<ModuleOperationEntity> _savedOperations = [];

        public SaveModuleInputPortTests()
        {
            _moduleService.Setup(s => s.SaveAsync(It.IsAny<ModuleEntity>(), It.IsAny<IReadOnlyCollection<ModuleOperationEntity>>(), It.IsAny<CancellationToken>()))
                .Callback<ModuleEntity, IReadOnlyCollection<ModuleOperationEntity>, CancellationToken>((m, ops, _) =>
                {
                    _savedModule = m;
                    _savedOperations = [.. ops];
                })
                .ReturnsAsync((ModuleEntity m, IReadOnlyCollection<ModuleOperationEntity> _, CancellationToken _) => m);
        }

        private SaveModuleInputPort CreateInputPort() => new(_moduleService.Object);

        private static SaveModuleInputDTO Input(int? id, params string[] operations) => new()
        {
            Id = id,
            Code = "customers",
            ParentCode = " ",
            Name = " Clientes ",
            Title = "Clientes",
            Type = "MENU",
            OperationCodes = [.. operations]
        };

        [Fact]
        public async Task Alta_guarda_modulo_y_pares_nuevos_en_una_llamada()
        {
            var output = await CreateInputPort().ExecuteAsync(Input(null, "create", "EDIT", "create"));

            _moduleService.Verify(s => s.SaveAsync(It.IsAny<ModuleEntity>(), It.IsAny<IReadOnlyCollection<ModuleOperationEntity>>(), It.IsAny<CancellationToken>()), Times.Once);
            _moduleService.Verify(s => s.GetModuleOperationsIncludingDeletedAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
            Assert.NotNull(_savedModule);
            Assert.Equal("CUSTOMERS", _savedModule.Code);
            Assert.Null(_savedModule.ParentCode);
            Assert.Equal("Clientes", _savedModule.Name);
            Assert.Equal(["CREATE", "EDIT"], _savedOperations.Select(x => x.OperationCode));
            Assert.All(_savedOperations, x => Assert.True(x.Id == 0 && x.ModuleCode == "CUSTOMERS" && x.IsActive));
            Assert.Equal("Módulo creado correctamente.", output.Message);
        }

        [Fact]
        public async Task Edicion_reactiva_borrados_da_de_baja_sobrantes_y_no_toca_los_vigentes()
        {
            var vigente = new ModuleOperationEntity { Id = 1, ModuleCode = "CUSTOMERS", OperationCode = "CREATE", IsActive = true };
            var borrado = new ModuleOperationEntity { Id = 2, ModuleCode = "CUSTOMERS", OperationCode = "EDIT", IsActive = false, IsDeleted = true };
            var sobrante = new ModuleOperationEntity { Id = 3, ModuleCode = "CUSTOMERS", OperationCode = "DELETE", IsActive = true };

            _moduleService.Setup(s => s.GetByIdAsync(4, It.IsAny<CancellationToken>())).ReturnsAsync(new ModuleEntity { Id = 4, Code = "CUSTOMERS" });
            _moduleService.Setup(s => s.GetModuleOperationsIncludingDeletedAsync("CUSTOMERS", It.IsAny<CancellationToken>()))
                .ReturnsAsync([vigente, borrado, sobrante]);

            var output = await CreateInputPort().ExecuteAsync(Input(4, "CREATE", "EDIT", "DOWNLOAD"));

            Assert.DoesNotContain(vigente, _savedOperations);
            Assert.Contains(borrado, _savedOperations);
            Assert.True(borrado.IsActive && !borrado.IsDeleted);
            Assert.Contains(sobrante, _savedOperations);
            Assert.True(!sobrante.IsActive && sobrante.IsDeleted);
            var nuevo = Assert.Single(_savedOperations, x => x.Id == 0);
            Assert.Equal("DOWNLOAD", nuevo.OperationCode);
            Assert.Equal("Módulo actualizado correctamente.", output.Message);
        }

        [Fact]
        public async Task Edicion_de_modulo_que_ya_no_existe_da_404_sin_guardar()
        {
            await Assert.ThrowsAsync<NotFoundException>(() => CreateInputPort().ExecuteAsync(Input(4, "CREATE")));

            _moduleService.Verify(s => s.SaveAsync(It.IsAny<ModuleEntity>(), It.IsAny<IReadOnlyCollection<ModuleOperationEntity>>(), It.IsAny<CancellationToken>()), Times.Never);
        }
    }
}
