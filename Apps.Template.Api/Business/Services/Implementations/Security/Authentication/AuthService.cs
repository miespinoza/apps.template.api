using Apps.Template.Api.AppDomain.Entities.Security;
using Apps.Template.Api.Business.Services.Interfaces.Security.Authentication;
using Apps.Template.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Apps.Template.Api.Business.Services.Implementations.Security.Authentication
{
    public class AuthService : IAuthService
    {
        private readonly IBaseRepository<UserEntity> _repository;
        private readonly IUnitOfWork _unitOfWork;

        public AuthService(
            IBaseRepository<UserEntity> repository,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<UserEntity> CreateAsync(UserEntity entity, CancellationToken cancellationToken = default)
        {
            await _repository.AddAsync(entity, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return entity;
        }

        public async Task<bool> ExistsByUsernameAsync(string username, CancellationToken cancellationToken = default)
        {
            return await _repository.Query()
                .AnyAsync(x => x.Username == username,
                cancellationToken);
        }

        public async Task<UserEntity?> GetActiveUserByUsernameAsync(string username, 
            CancellationToken cancellationToken = default)
        {
            return await _repository.Query()
            .FirstOrDefaultAsync(
                x => x.Username == username && x.IsActive,
                cancellationToken); 
        }
    }
}
