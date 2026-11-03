using Apps.Template.Api.Business.Contracts;
using Apps.Template.Api.Business.Services.Interfaces.Security.Authentication;
using Apps.Template.Api.Common.Errors;
using Apps.Template.Api.Common.Exceptions;
using Apps.Template.Api.Security.Authentication;
using System.Diagnostics.CodeAnalysis;

namespace Apps.Template.Api.Business.UseCases.Security.Authentication.Login
{
    public interface ILoginInputPort : IInputPort<LoginInputDTO, LoginOutputDTO>
    {
    }

    public class LoginInputPort : ILoginInputPort
    {
        public const string InvalidCredentialsMessage = "Usuario o contraseña incorrectos.";

        private readonly IAuthService _authService;
        private readonly IJwtTokenService _jwtTokenService;

        public LoginInputPort(IAuthService authService, IJwtTokenService jwtTokenService)
        {
            _authService = authService;
            _jwtTokenService = jwtTokenService;
        }

        public async Task<LoginOutputDTO> ExecuteAsync(LoginInputDTO input, CancellationToken cancellationToken = default)
        {
            var user = await _authService.GetActiveUserByUsernameAsync(input.Username.Trim(), cancellationToken);

            // Mismo mensaje si el usuario no existe o la contraseña no coincide: no revela qué usuarios hay.
            if (user is null || !BCrypt.Net.BCrypt.Verify(input.Password, user.Credential))
                ThrowInvalidCredentials();

            var token = _jwtTokenService.CreateToken(user);

            return new LoginOutputDTO
            {
                Token = token.Token,
                ExpiresAt = token.ExpiresAt,
                UserId = user.Id,
                EmployeeId = user.EmployeeId,
                Username = user.Username,
                IsDeveloper = user.IsDeveloper
            };
        }

        /// <summary>400 y no 401: el 401 lo reserva el contrato para la sesión vencida.</summary>
        [DoesNotReturn]
        private static void ThrowInvalidCredentials()
            => throw new BusinessException(ErrorCodes.InvalidCredentials, InvalidCredentialsMessage);
    }
}
