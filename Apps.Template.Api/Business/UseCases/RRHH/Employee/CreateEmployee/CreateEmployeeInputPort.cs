using Apps.Template.Api.AppDomain.Entities.RRHH;
using Apps.Template.Api.Business.Contracts;
using Apps.Template.Api.Business.Services.Interfaces.RRHH.Employee;

namespace Apps.Template.Api.Business.UseCases.RRHH.Employee.CreateEmployee
{
    public interface ICreateEmployeeInputPort : IInputPort<CreateEmployeeInputDTO, CreateEmployeeOutputDTO>
    {
    }

    public class CreateEmployeeInputPort : ICreateEmployeeInputPort
    {
        private readonly IEmployeeService _employeeService;

        public CreateEmployeeInputPort(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        public async Task<CreateEmployeeOutputDTO> ExecuteAsync(CreateEmployeeInputDTO input, CancellationToken cancellationToken = default)
        {
            // La auditoría (CreatedAt, CreatedBy) la llena el interceptor al guardar.
            var entity = new EmployeeEntity
            {
                EmployeeCode = input.EmployeeCode.Trim(),
                Fullname = input.Fullname.Trim(),
                Email = input.Email.Trim()
            };

            var saved = await _employeeService.CreateAsync(entity, cancellationToken);

            return new CreateEmployeeOutputDTO
            {
                Id = saved.Id,
                EmployeeCode = saved.EmployeeCode,
                Fullname = saved.Fullname,
                Email = saved.Email,
                Message = "Colaborador creado correctamente."
            };
        }
    }
}
