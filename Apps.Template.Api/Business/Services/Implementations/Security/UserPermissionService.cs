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

        public UserPermissionService(IBaseRepository<UserModuleEntity> userModuleRepository, 
            IBaseRepository<UserModuleOperationEntity> userModuleOperationRepository, IUnitOfWork unitOfWork)
        {
            _userModuleRepository = userModuleRepository;
            _userModuleOperationRepository = userModuleOperationRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<UserModuleEntity> SaveModuleToUserAsync(UserModuleEntity entity, CancellationToken cancellationToken = default)
        {
            await _userModuleRepository.AddAsync(entity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return entity;
        }

        public async Task<UserModuleEntity> UpdateModuleToUserAsync(UserModuleEntity entity, CancellationToken cancellationToken = default)
        {
            _userModuleRepository.Update(entity);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return entity;
        }

        public async Task<List<string>> GetModuleCodesByUserAsync(int userId, 
            CancellationToken cancellationToken = default)
        {
            return await _userModuleRepository.Query()
                .Where(x =>
                    x.UserId == userId &&
                    x.IsActive)
                .Select(x => x.ModuleCode)
                .Distinct()
                .ToListAsync(cancellationToken);
        }

        public async Task<List<UserModuleOperationEntity>> GetUserModuleOperationsAsync(int userId,
            CancellationToken cancellationToken = default)
        {
            return await _userModuleOperationRepository.Query()
            .Where(x =>
                x.UserId == userId &&
                x.IsActive)
            .ToListAsync(cancellationToken);
        }

        public async Task<bool> UserModuleExistsAsync(int userId, string moduleCode, 
            CancellationToken cancellationToken = default)
        {
            moduleCode = moduleCode.Trim().ToUpper();

            return await _userModuleRepository.Query()
                .AnyAsync(x => x.UserId == userId && 
                    x.IsActive &&
                    x.ModuleCode == moduleCode,
                    cancellationToken);
        }

        public async Task<bool> UserModuleOperationExistsAsync(int userId, string moduleCode, string operationCode, CancellationToken cancellationToken = default)
        {
            moduleCode = moduleCode.Trim().ToUpper();
            operationCode = operationCode.Trim().ToUpper();

            return await _userModuleOperationRepository.Query()
                .AnyAsync(x => x.UserId == userId &&
                    x.ModuleCode == moduleCode &&
                    x.OperationCode == operationCode &&
                    x.IsActive,
                    cancellationToken);
        }

        public async Task<UserModuleEntity?> GetUserModuleAsync(int userId, string moduleCode, CancellationToken cancellationToken = default)
        {
            var normalizedModuleCode = moduleCode.Trim().ToUpper();

            return await _userModuleRepository.Query()
                .FirstOrDefaultAsync(
                    x => x.UserId == userId &&
                         x.ModuleCode == normalizedModuleCode,
                    cancellationToken);
        }

        public async Task<UserModuleOperationEntity> SaveOperationToUserAsync(UserModuleOperationEntity entity,
            CancellationToken cancellationToken = default)
        {
            await _userModuleOperationRepository.AddAsync(entity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return entity;
        }

        public async Task<UserModuleOperationEntity> UpdateOperationToUserAsync(UserModuleOperationEntity entity, CancellationToken cancellationToken = default)
        {
            _userModuleOperationRepository.Update(entity);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return entity;
        }

        public async Task<UserModuleOperationEntity?> GetUserModuleOperationsAsync(int userId, string moduleCode, string operationCode, CancellationToken cancellationToken = default)
        {
            var normalizedModuleCode = moduleCode.Trim().ToUpper();
            var normalizedOperationCode = operationCode.Trim().ToUpper();

            return await _userModuleOperationRepository.Query()
                .FirstOrDefaultAsync(
                    x => x.UserId == userId &&
                         x.ModuleCode == normalizedModuleCode &&
                         x.OperationCode == normalizedOperationCode,
                    cancellationToken);
        }
    }
}
