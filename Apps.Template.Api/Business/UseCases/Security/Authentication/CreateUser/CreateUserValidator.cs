using Apps.Template.Api.Business.Contracts;

namespace Apps.Template.Api.Business.UseCases.Security.Authentication.CreateUser
{
    public class CreateUserValidator : IRequestValidator<CreateUserInputDTO, CreateUserOutputDTO>
    {
        public Task<List<string>> ValidateAsync(CreateUserInputDTO input, CancellationToken cancellationToken = default)
        {
            var errors = new List<string>();

            if (input.EmployeeId <= 0)
                errors.Add("El empleado es requerido.");

            if (string.IsNullOrWhiteSpace(input.Username))
                errors.Add("El usuario es requerido.");

            if (string.IsNullOrWhiteSpace(input.Password))
                errors.Add("La contraseña es requerida.");

            return Task.FromResult(errors);
        }
    }
}
