using Apps.Template.Api.AppDomain.Entities.RRHH;

namespace Apps.Template.Api.Business.Services.Interfaces.RRHH.Employee
{
    public interface IEmployeeService
    {
        Task<bool> ExistsByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<bool> ExistsByCodeAsync(string employeeCode, CancellationToken cancellationToken = default);

        Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default);

        /// <summary>Guarda el colaborador que armó el InputPort, en una sola llamada.</summary>
        Task<EmployeeEntity> CreateAsync(EmployeeEntity entity, CancellationToken cancellationToken = default);
    }
}
