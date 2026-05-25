using Apps.Template.Api.AppDomain.Entities.RRHH;
using Apps.Template.Api.Business.UseCases.RRHH.Employee.CreateEmployee;

namespace Apps.Template.Api.Business.Services.Interfaces.RRHH.Employee
{
    public interface IEmployeeService
    {
        Task<EmployeeEntity> CreateAsync(
            CreateEmployeeInputDTO input,
            CancellationToken cancellationToken = default);
    }
}
