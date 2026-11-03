using Apps.Template.Api.AppDomain.Entities.Security;
using Apps.Template.Api.Business.Services.Interfaces.Security;
using Apps.Template.Api.Business.UseCases.Security.Operations.SaveOperation;
using Moq;

namespace Apps.Template.Api.Tests.UseCases.Security.Operations.SaveOperation
{
    /// <summary>Cubre alta y edición de operaciones: campos, código duplicado y código inmutable.</summary>
    public class SaveOperationValidatorTests
    {
        private readonly Mock<IOperationService> _operationService = new();

        private SaveOperationValidator CreateValidator() => new(_operationService.Object);

        [Fact]
        public async Task Sin_campos_corta_sin_consultar_la_base()
        {
            var errors = await CreateValidator().ValidateAsync(new SaveOperationInputDTO());

            Assert.Equal(["El código de la operación es requerido.", "El nombre de la operación es requerido."], errors);
            _operationService.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Codigo_con_punto_se_rechaza()
        {
            var errors = await CreateValidator().ValidateAsync(new SaveOperationInputDTO { Code = "A.B", Name = "X" });

            Assert.Equal(["El código de la operación no puede contener puntos."], errors);
            _operationService.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Alta_con_codigo_existente_se_rechaza_comparando_normalizado()
        {
            _operationService.Setup(s => s.ExistsByCodeAsync("APPROVE", null, It.IsAny<CancellationToken>())).ReturnsAsync(true);

            var errors = await CreateValidator().ValidateAsync(new SaveOperationInputDTO { Code = " approve ", Name = "Aprobar" });

            Assert.Equal(["Ya existe una operación con el código APPROVE."], errors);
        }

        [Fact]
        public async Task Edicion_de_operacion_inexistente_se_rechaza()
        {
            var errors = await CreateValidator().ValidateAsync(new SaveOperationInputDTO { Id = 9, Code = "APPROVE", Name = "Aprobar" });

            Assert.Equal(["La operación que intentas editar no existe."], errors);
        }

        [Fact]
        public async Task Edicion_no_puede_cambiar_el_codigo()
        {
            _operationService.Setup(s => s.GetByIdAsync(9, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new OperationEntity { Id = 9, Code = "APPROVE" });

            var errors = await CreateValidator().ValidateAsync(new SaveOperationInputDTO { Id = 9, Code = "REJECT", Name = "Rechazar" });

            Assert.Equal(["El código de una operación no se puede cambiar. Crea una operación nueva si necesitas otro código."], errors);
        }

        [Fact]
        public async Task Edicion_valida_no_revisa_duplicados()
        {
            _operationService.Setup(s => s.GetByIdAsync(9, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new OperationEntity { Id = 9, Code = "APPROVE" });

            var errors = await CreateValidator().ValidateAsync(new SaveOperationInputDTO { Id = 9, Code = "approve", Name = "Aprobar" });

            Assert.Empty(errors);
            _operationService.Verify(s => s.ExistsByCodeAsync(It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<CancellationToken>()), Times.Never);
        }
    }
}
