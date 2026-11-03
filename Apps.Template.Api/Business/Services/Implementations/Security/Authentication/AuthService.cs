using Apps.Template.Api.AppDomain.Entities.Security;
using Apps.Template.Api.Business.Services.Interfaces.Security.Authentication;
using Apps.Template.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Apps.Template.Api.Business.Services.Implementations.Security.Authentication
{
    public class AuthService : IAuthService
    {
        private readonly IReadonlyRepository<UserEntity> _repository;

        public AuthService(IReadonlyRepository<UserEntity> repository)
        {
            _repository = repository;
        }

        public Task<UserEntity?> GetActiveUserByUsernameAsync(string username, CancellationToken cancellationToken = default)
            => _repository.Query().FirstOrDefaultAsync(x => x.Username == username && x.IsActive, cancellationToken);
    }
}
