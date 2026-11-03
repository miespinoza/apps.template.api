using Apps.Template.Api.AppDomain.Entities.Security;
using Apps.Template.Api.Business.Services.Interfaces.Security;
using Apps.Template.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Apps.Template.Api.Business.Services.Implementations.Security
{
    public class UserService : IUserService
    {
        private readonly IBaseRepository<UserEntity> _repository;
        private readonly IUnitOfWork _unitOfWork;

        public UserService(IBaseRepository<UserEntity> repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public Task<bool> ExistsByIdAsync(int userId, CancellationToken cancellationToken = default)
            => _repository.Query().AnyAsync(x => x.Id == userId && x.IsActive, cancellationToken);

        // Sin filtro de borrado: los índices únicos de Username y EmployeeId también cuentan las filas borradas.
        public Task<bool> ExistsByUsernameAsync(string username, CancellationToken cancellationToken = default)
            => _repository.QueryUnfiltered().AnyAsync(x => x.Username == username, cancellationToken);

        public Task<bool> ExistsByEmployeeIdAsync(int employeeId, CancellationToken cancellationToken = default)
            => _repository.QueryUnfiltered().AnyAsync(x => x.EmployeeId == employeeId, cancellationToken);

        public async Task<UserEntity> CreateAsync(UserEntity entity, CancellationToken cancellationToken = default)
        {
            await _repository.AddAsync(entity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return entity;
        }
    }
}
