using Apps.Template.Api.AppDomain.Entities.Security;
using Apps.Template.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Apps.Template.Api.Security.Permissions
{
    public class PermissionService : IPermissionService
    {
        private readonly IReadonlyRepository<UserEntity> _userRepository;
        private readonly IReadonlyRepository<UserModuleOperationEntity> _userModuleOperationRepository;

        public PermissionService(
            IReadonlyRepository<UserEntity> userRepository,
            IReadonlyRepository<UserModuleOperationEntity> userModuleOperationRepository)
        {
            _userRepository = userRepository;
            _userModuleOperationRepository = userModuleOperationRepository;
        }

        public async Task<bool> HasPermissionAsync(int userId, string permission, 
            CancellationToken cancellationToken = default)
        {
            var user = await _userRepository.Query()
            .Where(x => x.Id == userId && x.IsActive)
            .Select(x => new
            {
                x.Id,
                x.IsDeveloper
            })
            .FirstOrDefaultAsync(cancellationToken);

            if (user is null)
                return false;

            if (user.IsDeveloper)
                return true;

            var parts = permission.Split('.');

            if (parts.Length != 2)
                return false;

            var moduleCode = parts[0];
            var operationCode = parts[1];

            return await _userModuleOperationRepository.Query()
                .AnyAsync(x =>
                    x.UserId == userId &&
                    x.ModuleCode == moduleCode &&
                    x.OperationCode == operationCode,
                    cancellationToken);
        }
    }
}
