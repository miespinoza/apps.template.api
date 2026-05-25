using Apps.Template.Api.Business.Mappers.Interfaces;
using Apps.Template.Api.Business.Services.Interfaces.RRHH.Employee;

namespace Apps.Template.Api.Business.UseCases.RRHH.Employee.CreateEmployee
{
    public class CreateEmployeeInputPort : ICreateEmployeeInputPort
    {
        private readonly IEmployeeService _employeeService;
        private readonly IMapperService _mapper;

        public CreateEmployeeInputPort(
            IEmployeeService employeeService,
            IMapperService mapper)
        {
            _employeeService = employeeService;
            _mapper = mapper;
        }
        public async Task<CreateEmployeeOutputDTO> ExecuteAsync(CreateEmployeeInputDTO input, CancellationToken cancellationToken = default)
        {
            var employee = await _employeeService.CreateAsync(
                input,
                cancellationToken);

            var output = _mapper.Map<CreateEmployeeOutputDTO>(employee);

            output.Message = "Empleado creado correctamente.";

            return output;
        }
    }
}
