using Apps.Template.Api.AppDomain.Entities.Security;
using Apps.Template.Api.Business.UseCases.Security.Authentication.Login;

namespace Apps.Template.Api.Business.Services.Interfaces.Security.Authentication
{
    public interface IAuthService
    {
        Task<UserEntity?> GetActiveUserByUsernameAsync(string username,
            CancellationToken cancellationToken = default);

        Task<bool> ExistsByUsernameAsync(string username,
            CancellationToken cancellationToken = default);

        Task<UserEntity> CreateAsync(UserEntity entity,
            CancellationToken cancellationToken = default);
    }
}
