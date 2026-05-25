using Apps.Template.Api.AppDomain.Entities.Security;
using Apps.Template.Api.Business.Contracts;
using Apps.Template.Api.Business.Services.Interfaces.Security.Authentication;
using Apps.Template.Api.Common.Errors;
using Apps.Template.Api.Common.Exceptions;
using Apps.Template.Api.Security.CurrentUser;

namespace Apps.Template.Api.Business.UseCases.Security.Authentication.CreateUser
{
    public interface ICreateUserInputPort : IInputPort<CreateUserInputDTO, CreateUserOutputDTO>
    {

    }
    public class CreateUserInputPort : ICreateUserInputPort
    {
        private readonly IAuthService _authService;
        private readonly ICurrentUserService _currentUser;

        public CreateUserInputPort(IAuthService authService, ICurrentUserService currentUser)
        {
            _authService = authService;
            _currentUser = currentUser;
        }

        public async Task<CreateUserOutputDTO> ExecuteAsync(CreateUserInputDTO input, CancellationToken cancellationToken = default)
        {
            var exist = await _authService
                .ExistsByUsernameAsync(input.Username, cancellationToken);

            if (exist)
            {
                throw new BusinessException(ErrorCodes.ValidationError,"El usuario ya existe.");
            }

            var user = new UserEntity
            {
                Username = input.Username,
                EmployeeId = input.EmployeeId,
                IsActive = true,
                IsDeveloper = input.IsDeveloper,
                Credential = GenerateCredential(input.Password),
                CreatedAt = DateTime.Now,
                CreatedBy = _currentUser.UserId ?? 0
            };

            user = await _authService.CreateAsync(user, cancellationToken);

            return new CreateUserOutputDTO
            {
                Id = user.Id,
                EmployeeId = user.EmployeeId,
                Username = user.Username,
                IsActive = user.IsActive,
            };
        }

        private static string GenerateCredential(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }
    }
}
