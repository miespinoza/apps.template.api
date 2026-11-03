using Apps.Template.Api.Business.Contracts;
using Apps.Template.Api.Business.Services.Interfaces.RRHH.Employee;
using Apps.Template.Api.Business.Services.Interfaces.Security;

namespace Apps.Template.Api.Business.UseCases.Security.Authentication.CreateUser
{
    public class CreateUserValidator : IRequestValidator<CreateUserInputDTO, CreateUserOutputDTO>
    {
        public const int MaxUsernameLength = 100;
        public const int MinPasswordLength = 8;

        /// <summary>BCrypt solo usa los primeros 72 bytes: más largo daría una falsa sensación de seguridad.</summary>
        public const int MaxPasswordLength = 72;

        private readonly IUserService _userService;
        private readonly IEmployeeService _employeeService;

        public CreateUserValidator(IUserService userService, IEmployeeService employeeService)
        {
            _userService = userService;
            _employeeService = employeeService;
        }

        public async Task<List<string>> ValidateAsync(CreateUserInputDTO input, CancellationToken cancellationToken = default)
        {
            var errors = new List<string>();
            var username = input.Username?.Trim() ?? string.Empty;
            var password = input.Password ?? string.Empty;

            // 1. Campos, sin base de datos.
            if (input.EmployeeId <= 0)
                errors.Add("El colaborador es requerido.");

            if (username.Length == 0)
                errors.Add("El nombre de usuario es requerido.");
            else if (username.Length > MaxUsernameLength)
                errors.Add($"El nombre de usuario no puede tener más de {MaxUsernameLength} caracteres.");
            else if (username.Any(char.IsWhiteSpace))
                errors.Add("El nombre de usuario no puede tener espacios.");

            if (password.Length == 0)
                errors.Add("La contraseña es requerida.");
            else if (password.Length < MinPasswordLength || password.Length > MaxPasswordLength)
                errors.Add($"La contraseña debe tener entre {MinPasswordLength} y {MaxPasswordLength} caracteres.");
            else if (!password.Any(char.IsLetter) || !password.Any(char.IsDigit))
                errors.Add("La contraseña debe combinar letras y números.");

            if (errors.Count > 0)
                return errors;

            // 2. Reglas que consultan la base.
            if (!await _employeeService.ExistsByIdAsync(input.EmployeeId, cancellationToken))
            {
                errors.Add("El colaborador indicado no existe.");
                return errors;
            }

            if (await _userService.ExistsByEmployeeIdAsync(input.EmployeeId, cancellationToken))
                errors.Add("El colaborador ya tiene un usuario. Cada colaborador puede tener un solo usuario.");

            if (await _userService.ExistsByUsernameAsync(username, cancellationToken))
                errors.Add($"El nombre de usuario {username} ya está en uso. Elige otro.");

            return errors;
        }
    }
}
