using Apps.Template.Api.AppDomain.Entities.Security;
using Apps.Template.Api.Business.Contracts;
using Apps.Template.Api.Business.Services.Interfaces.Security;
using Apps.Template.Api.Business.UseCases.Security.Modules.GetAllModules;
using Apps.Template.Api.Business.UseCases.Security.Modules.GetModuleByCode;
using Apps.Template.Api.Common.Exceptions;
using Moq;

namespace Apps.Template.Api.Tests.UseCases.Security.Modules.GetModuleByCode
{
    /// <summary>
    /// Usa ByCodeValidator (genérico), así que no hay ValidatorTests: se cubre el InputPort.
    /// </summary>
    public class GetModuleByCodeInputPortTests
    {
        private readonly Mock<IModuleService> _moduleService = new();
        private readonly Mock<IOperationService> _operationService = new();

        private GetModuleByCodeInputPort CreateInputPort() => new(_moduleService.Object, _operationService.Object);

        [Fact]
        public async Task Modulo_inexistente_da_404()
        {
            var ex = await Assert.ThrowsAsync<NotFoundException>(
                () => CreateInputPort().ExecuteAsync(new ByCodeInputDTO<GetModuleOutputDTO> { Code = "nada" }));

            Assert.Equal("No se encontró el módulo indicado.", ex.Message);
            _operationService.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Busca_por_codigo_normalizado_y_solo_pide_operaciones_de_pares_activos()
        {
            _moduleService.Setup(s => s.GetByCodeAsync("USERS", It.IsAny<CancellationToken>())).ReturnsAsync(new ModuleEntity
            {
                Id = 2,
                Code = "USERS",
                ModuleOperations =
                [
                    new ModuleOperationEntity { OperationCode = "CREATE", IsActive = true },
                    new ModuleOperationEntity { OperationCode = "EDIT", IsActive = false }
                ]
            });
            _operationService.Setup(s => s.GetActiveByCodesAsync(It.IsAny<IReadOnlyCollection<string>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync([new OperationEntity { Id = 1, Code = "CREATE", Name = "Crear", IsActive = true }]);

            var output = await CreateInputPort().ExecuteAsync(new ByCodeInputDTO<GetModuleOutputDTO> { Code = " users " });

            _operationService.Verify(s => s.GetActiveByCodesAsync(
                It.Is<IReadOnlyCollection<string>>(c => c.SequenceEqual(new[] { "CREATE" })), It.IsAny<CancellationToken>()), Times.Once);
            Assert.Equal("USERS", output.Code);
            Assert.Equal("CREATE", Assert.Single(output.OperationCodes).Code);
        }
    }
}
