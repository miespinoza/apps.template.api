using Apps.Template.Api.Business.Contracts;
using Apps.Template.Api.Business.Services.Interfaces.Security.Authentication;
using Apps.Template.Api.Common.Errors;
using Apps.Template.Api.Common.Exceptions;
using Apps.Template.Api.Security.Authentication;

namespace Apps.Template.Api.Business.UseCases.Security.Authentication.Login
{
    public interface ILoginInputPort : IInputPort<LoginInputDTO, LoginOutputDTO>
    {
    }

    public class LoginInputPort : ILoginInputPort
    {
        private readonly IAuthService _authService;
        private readonly IJwtTokenService _jwtTokenService;

        public LoginInputPort(IAuthService authService, IJwtTokenService jwtTokenService)
        {
            _authService = authService;
            _jwtTokenService = jwtTokenService;
        }

        public async Task<LoginOutputDTO> ExecuteAsync(LoginInputDTO input, 
            CancellationToken cancellationToken = default)
        {
            var user = await _authService.GetActiveUserByUsernameAsync(
                input.Username,
                cancellationToken);

            if (user is null)
                ThrowInvalidCredentials();

            if (!VerifyPassword(input.Password, user.Credential))
                ThrowInvalidCredentials();

            var token = _jwtTokenService.GetJwtToken(user);

            return new LoginOutputDTO
            {
                Token = token,
                ExpiresAt = _jwtTokenService.GetJwtExpiration(),
                UserId = user.Id,
                EmployeeId = user.EmployeeId,
                Username = user.Username,
                IsDeveloper = user.IsDeveloper
            };
        }

        private static bool VerifyPassword(string password, string credential)
        {
            return BCrypt.Net.BCrypt.Verify(password, credential);
        }

        private static void ThrowInvalidCredentials()
        {
            throw new BusinessException(
                ErrorCodes.Unauthorized,
                "Usuario o contraseña inválidos.");
        }
    }
}
