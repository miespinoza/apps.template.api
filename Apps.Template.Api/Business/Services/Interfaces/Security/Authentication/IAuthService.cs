using Apps.Template.Api.AppDomain.Entities.Security;

namespace Apps.Template.Api.Business.Services.Interfaces.Security.Authentication
{
    public interface IAuthService
    {
        Task<UserEntity?> GetActiveUserByUsernameAsync(string username, CancellationToken cancellationToken = default);
    }
}
