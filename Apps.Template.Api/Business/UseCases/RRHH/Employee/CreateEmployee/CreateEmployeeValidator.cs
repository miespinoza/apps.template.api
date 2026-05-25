using Apps.Template.Api.Business.Contracts;

namespace Apps.Template.Api.Business.UseCases.RRHH.Employee.CreateEmployee
{
    public class CreateEmployeeValidator
        : IRequestValidator<CreateEmployeeInputDTO, CreateEmployeeOutputDTO>
    {
        public Task<List<string>> ValidateAsync(CreateEmployeeInputDTO input, CancellationToken cancellationToken = default)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(input.EmployeeCode))
                errors.Add("El código del empleado es requerido.");

            if (string.IsNullOrWhiteSpace(input.Fullname))
                errors.Add("El nombre del empleado es requerido.");

            if (string.IsNullOrWhiteSpace(input.Email))
                errors.Add("El correo del empleado es requerido.");

            return Task.FromResult(errors);
        }
    }
}
