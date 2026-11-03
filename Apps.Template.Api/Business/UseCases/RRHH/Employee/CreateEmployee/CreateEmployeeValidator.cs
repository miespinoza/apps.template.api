using Apps.Template.Api.Business.Contracts;
using Apps.Template.Api.Business.Services.Interfaces.RRHH.Employee;
using System.Net.Mail;

namespace Apps.Template.Api.Business.UseCases.RRHH.Employee.CreateEmployee
{
    public class CreateEmployeeValidator : IRequestValidator<CreateEmployeeInputDTO, CreateEmployeeOutputDTO>
    {
        // Largos de las columnas (EmployeeConfiguration).
        public const int MaxCodeLength = 50;
        public const int MaxFullnameLength = 200;
        public const int MaxEmailLength = 200;

        private readonly IEmployeeService _employeeService;

        public CreateEmployeeValidator(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        public async Task<List<string>> ValidateAsync(CreateEmployeeInputDTO input, CancellationToken cancellationToken = default)
        {
            var errors = new List<string>();

            // 1. Campos, sin base de datos.
            var code = input.EmployeeCode?.Trim() ?? string.Empty;
            var fullname = input.Fullname?.Trim() ?? string.Empty;
            var email = input.Email?.Trim() ?? string.Empty;

            if (code.Length == 0)
                errors.Add("El código del colaborador es requerido.");
            else if (code.Length > MaxCodeLength)
                errors.Add($"El código del colaborador no puede tener más de {MaxCodeLength} caracteres.");

            if (fullname.Length == 0)
                errors.Add("El nombre del colaborador es requerido.");
            else if (fullname.Length > MaxFullnameLength)
                errors.Add($"El nombre del colaborador no puede tener más de {MaxFullnameLength} caracteres.");

            if (email.Length == 0)
                errors.Add("El correo del colaborador es requerido.");
            else if (email.Length > MaxEmailLength)
                errors.Add($"El correo del colaborador no puede tener más de {MaxEmailLength} caracteres.");
            else if (!IsValidEmail(email))
                errors.Add("El correo del colaborador no tiene un formato válido. Revisa que tenga la forma nombre@dominio.com.");

            if (errors.Count > 0)
                return errors;

            // 2. Reglas que consultan la base.
            if (await _employeeService.ExistsByCodeAsync(code, cancellationToken))
                errors.Add($"Ya existe un colaborador con el código {code}. Usa otro código.");

            if (await _employeeService.ExistsByEmailAsync(email, cancellationToken))
                errors.Add($"Ya existe un colaborador con el correo {email}. Usa otro correo.");

            return errors;
        }

        private static bool IsValidEmail(string email)
            => MailAddress.TryCreate(email, out var address) && address.Address == email;
    }
}
