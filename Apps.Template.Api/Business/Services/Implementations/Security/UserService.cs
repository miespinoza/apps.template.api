using Apps.Template.Api.AppDomain.Entities.Security;
using Apps.Template.Api.Business.Services.Interfaces.Security;
using Apps.Template.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Apps.Template.Api.Business.Services.Implementations.Security
{
    public class UserService : IUserService
    {
        private readonly IBaseRepository<UserEntity> _repository;

        public UserService(IBaseRepository<UserEntity> repository)
        {
            _repository = repository;
        }
        public async Task<bool> ExistsByIdAsync(int userId, CancellationToken cancellationToken = default)
            => await _repository.Query().AnyAsync(x => x.Id == userId && x.IsActive, cancellationToken);
    }
}
