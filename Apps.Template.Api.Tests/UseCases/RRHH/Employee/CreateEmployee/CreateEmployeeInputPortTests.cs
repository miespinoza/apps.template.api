using Apps.Template.Api.AppDomain.Entities.RRHH;
using Apps.Template.Api.Business.Services.Interfaces.RRHH.Employee;
using Apps.Template.Api.Business.UseCases.RRHH.Employee.CreateEmployee;
using Moq;

namespace Apps.Template.Api.Tests.UseCases.RRHH.Employee.CreateEmployee
{
    /// <summary>Cubre que el alta arma la entidad limpia y la guarda en una sola llamada.</summary>
    public class CreateEmployeeInputPortTests
    {
        private readonly Mock<IEmployeeService> _employeeService = new();

        [Fact]
        public async Task Guarda_una_vez_con_los_campos_sin_espacios_y_devuelve_el_id()
        {
            EmployeeEntity? saved = null;
            _employeeService.Setup(s => s.CreateAsync(It.IsAny<EmployeeEntity>(), It.IsAny<CancellationToken>()))
                .Callback<EmployeeEntity, CancellationToken>((e, _) => saved = e)
                .ReturnsAsync((EmployeeEntity e, CancellationToken _) => { e.Id = 15; return e; });

            var output = await new CreateEmployeeInputPort(_employeeService.Object).ExecuteAsync(new CreateEmployeeInputDTO
            {
                EmployeeCode = " EMP001 ",
                Fullname = " Juan Pérez ",
                Email = " juan.perez@empresa.com "
            });

            _employeeService.Verify(s => s.CreateAsync(It.IsAny<EmployeeEntity>(), It.IsAny<CancellationToken>()), Times.Once);
            Assert.NotNull(saved);
            Assert.Equal("EMP001", saved.EmployeeCode);
            Assert.Equal("Juan Pérez", saved.Fullname);
            Assert.Equal("juan.perez@empresa.com", saved.Email);
            Assert.Equal(15, output.Id);
            Assert.Equal("Colaborador creado correctamente.", output.Message);
        }
    }
}
