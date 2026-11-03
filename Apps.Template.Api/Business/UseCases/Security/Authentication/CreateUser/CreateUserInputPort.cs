using Apps.Template.Api.AppDomain.Entities.Security;
using Apps.Template.Api.Business.Contracts;
using Apps.Template.Api.Business.Services.Interfaces.Security;

namespace Apps.Template.Api.Business.UseCases.Security.Authentication.CreateUser
{
    public interface ICreateUserInputPort : IInputPort<CreateUserInputDTO, CreateUserOutputDTO>
    {
    }

    public class CreateUserInputPort : ICreateUserInputPort
    {
        private readonly IUserService _userService;

        public CreateUserInputPort(IUserService userService)
        {
            _userService = userService;
        }

        public async Task<CreateUserOutputDTO> ExecuteAsync(CreateUserInputDTO input, CancellationToken cancellationToken = default)
        {
            var user = new UserEntity
            {
                Username = input.Username.Trim(),
                EmployeeId = input.EmployeeId,
                IsActive = true,
                // Nunca desde la API: un desarrollador salta todos los permisos.
                IsDeveloper = false,
                Credential = BCrypt.Net.BCrypt.HashPassword(input.Password)
            };

            var saved = await _userService.CreateAsync(user, cancellationToken);

            return new CreateUserOutputDTO
            {
                Id = saved.Id,
                EmployeeId = saved.EmployeeId,
                Username = saved.Username,
                IsActive = saved.IsActive
            };
        }
    }
}
