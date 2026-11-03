using Apps.Template.Api.AppDomain.Entities.Security;
using Apps.Template.Api.Business.Services.Interfaces.Security;
using Apps.Template.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Apps.Template.Api.Business.Services.Implementations.Security
{
    public class UserPermissionService : IUserPermissionService
    {
        private readonly IBaseRepository<UserModuleEntity> _userModuleRepository;
        private readonly IBaseRepository<UserModuleOperationEntity> _userModuleOperationRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UserPermissionService(
            IBaseRepository<UserModuleEntity> userModuleRepository,
            IBaseRepository<UserModuleOperationEntity> userModuleOperationRepository,
            IUnitOfWork unitOfWork)
        {
            _userModuleRepository = userModuleRepository;
            _userModuleOperationRepository = userModuleOperationRepository;
            _unitOfWork = unitOfWork;
        }

        public Task<bool> IsModuleAssignedAsync(int userId, string moduleCode, CancellationToken cancellationToken = default)
            => _userModuleRepository.Query()
                .AnyAsync(x => x.UserId == userId && x.ModuleCode == moduleCode && x.IsActive, cancellationToken);

        public Task<bool> IsOperationAssignedAsync(int userId, string moduleCode, string operationCode,
            CancellationToken cancellationToken = default)
            => _userModuleOperationRepository.Query()
                .AnyAsync(x => x.UserId == userId && x.ModuleCode == moduleCode && x.OperationCode == operationCode && x.IsActive,
                    cancellationToken);

        public Task<UserModuleEntity?> GetUserModuleIncludingDeletedAsync(int userId, string moduleCode,
            CancellationToken cancellationToken = default)
            => _userModuleRepository.QueryUnfiltered()
                .FirstOrDefaultAsync(x => x.UserId == userId && x.ModuleCode == moduleCode, cancellationToken);

        public Task<UserModuleOperationEntity?> GetUserModuleOperationIncludingDeletedAsync(int userId, string moduleCode,
            string operationCode, CancellationToken cancellationToken = default)
            => _userModuleOperationRepository.QueryUnfiltered()
                .FirstOrDefaultAsync(x => x.UserId == userId && x.ModuleCode == moduleCode && x.OperationCode == operationCode,
                    cancellationToken);

        public Task<List<UserModuleOperationEntity>> GetActiveUserModuleOperationsAsync(int userId, string moduleCode,
            CancellationToken cancellationToken = default)
            => _userModuleOperationRepository.Query()
                .Where(x => x.UserId == userId && x.ModuleCode == moduleCode && x.IsActive)
                .ToListAsync(cancellationToken);

        public async Task SaveUserModuleAsync(UserModuleEntity userModule, IReadOnlyCollection<UserModuleOperationEntity> changedOperations,
            CancellationToken cancellationToken = default)
        {
            if (userModule.Id <= 0)
                await _userModuleRepository.AddAsync(userModule, cancellationToken);
            else
                _userModuleRepository.Update(userModule);

            _userModuleOperationRepository.UpdateRange(changedOperations);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task SaveUserModuleOperationAsync(UserModuleOperationEntity userModuleOperation,
            CancellationToken cancellationToken = default)
        {
            if (userModuleOperation.Id <= 0)
                await _userModuleOperationRepository.AddAsync(userModuleOperation, cancellationToken);
            else
                _userModuleOperationRepository.Update(userModuleOperation);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
