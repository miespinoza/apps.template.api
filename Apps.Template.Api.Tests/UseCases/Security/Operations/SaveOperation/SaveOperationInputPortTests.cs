using Apps.Template.Api.AppDomain.Entities.Security;
using Apps.Template.Api.Business.Services.Interfaces.Security;
using Apps.Template.Api.Business.UseCases.Security.Operations.SaveOperation;
using Apps.Template.Api.Common.Exceptions;
using Moq;

namespace Apps.Template.Api.Tests.UseCases.Security.Operations.SaveOperation
{
    /// <summary>Cubre el alta (código normalizado), la edición y la operación borrada tras validar.</summary>
    public class SaveOperationInputPortTests
    {
        private readonly Mock<IOperationService> _operationService = new();

        public SaveOperationInputPortTests()
        {
            _operationService.Setup(s => s.SaveAsync(It.IsAny<OperationEntity>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((OperationEntity o, CancellationToken _) => o);
        }

        private SaveOperationInputPort CreateInputPort() => new(_operationService.Object);

        [Fact]
        public async Task Alta_guarda_una_vez_con_codigo_normalizado()
        {
            var output = await CreateInputPort().ExecuteAsync(new SaveOperationInputDTO { Code = " approve ", Name = " Aprobar ", IsActive = true });

            _operationService.Verify(s => s.SaveAsync(
                It.Is<OperationEntity>(o => o.Id == 0 && o.Code == "APPROVE" && o.Name == "Aprobar" && o.IsActive),
                It.IsAny<CancellationToken>()), Times.Once);
            Assert.Equal("Operación creada correctamente.", output.Message);
        }

        [Fact]
        public async Task Edicion_conserva_el_codigo_y_cambia_nombre_y_estado()
        {
            _operationService.Setup(s => s.GetByIdAsync(9, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new OperationEntity { Id = 9, Code = "APPROVE", Name = "Viejo", IsActive = true });

            var output = await CreateInputPort().ExecuteAsync(new SaveOperationInputDTO { Id = 9, Code = "APPROVE", Name = "Aprobar", IsActive = false });

            _operationService.Verify(s => s.SaveAsync(
                It.Is<OperationEntity>(o => o.Id == 9 && o.Code == "APPROVE" && o.Name == "Aprobar" && !o.IsActive),
                It.IsAny<CancellationToken>()), Times.Once);
            Assert.Equal("Operación actualizada correctamente.", output.Message);
        }

        [Fact]
        public async Task Edicion_de_operacion_que_ya_no_existe_da_404_sin_guardar()
        {
            await Assert.ThrowsAsync<NotFoundException>(
                () => CreateInputPort().ExecuteAsync(new SaveOperationInputDTO { Id = 9, Code = "APPROVE", Name = "Aprobar" }));

            _operationService.Verify(s => s.SaveAsync(It.IsAny<OperationEntity>(), It.IsAny<CancellationToken>()), Times.Never);
        }
    }
}
