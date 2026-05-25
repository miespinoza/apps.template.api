using Apps.Template.Api.Business.Contracts;

namespace Apps.Template.Api.Business.UseCases.Security.Authentication.Login
{
    public class LoginValidator : IRequestValidator<LoginInputDTO, LoginOutputDTO>
    {
        public Task<List<string>> ValidateAsync(LoginInputDTO input, CancellationToken cancellationToken = default)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(input.Username))
                errors.Add("El usuario es requerido.");

            if (string.IsNullOrWhiteSpace(input.Password))
                errors.Add("La contraseña es requerida.");

            return Task.FromResult(errors);
        }
    }
}
