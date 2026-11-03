using Apps.Template.Api.AppDomain.Entities.Security;
using Apps.Template.Api.Business.Rules.Security;
using Apps.Template.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Apps.Template.Api.Security.Permissions
{
    public class PermissionService : IPermissionService
    {
        private readonly IReadonlyRepository<UserEntity> _userRepository;
        private readonly IReadonlyRepository<UserModuleEntity> _userModuleRepository;
        private readonly IReadonlyRepository<UserModuleOperationEntity> _userModuleOperationRepository;

        public PermissionService(
            IReadonlyRepository<UserEntity> userRepository,
            IReadonlyRepository<UserModuleEntity> userModuleRepository,
            IReadonlyRepository<UserModuleOperationEntity> userModuleOperationRepository)
        {
            _userRepository = userRepository;
            _userModuleRepository = userModuleRepository;
            _userModuleOperationRepository = userModuleOperationRepository;
        }

        public async Task<bool> HasAnyPermissionAsync(int userId, IReadOnlyCollection<string> permissions,
            CancellationToken cancellationToken = default)
        {
            var user = await _userRepository.Query()
                .Where(x => x.Id == userId && x.IsActive)
                .Select(x => new { x.IsDeveloper })
                .FirstOrDefaultAsync(cancellationToken);

            // Un usuario desactivado pierde el acceso aunque su token siga vigente.
            if (user is null)
                return false;

            // Los desarrolladores pasan siempre. Este indicador solo se cambia en la base, nunca desde la API.
            if (user.IsDeveloper)
                return true;

            var granted = await GetGrantedPermissionsAsync(userId, cancellationToken);

            return PermissionRules.IsGranted(granted, permissions);
        }

        public async Task<HashSet<string>> GetGrantedPermissionsAsync(int userId, CancellationToken cancellationToken = default)
        {
            // Las condiciones de IsDeleted sobre las navegaciones son explícitas: no dependen de cómo
            // EF aplique el filtro global en los joins.
            var modules = await _userModuleRepository.Query()
                .Where(x => x.UserId == userId
                    && x.IsActive
                    && x.Module.IsActive && !x.Module.IsDeleted)
                .Select(x => x.ModuleCode)
                .ToListAsync(cancellationToken);

            // Una operación solo cuenta si la pantalla también está asignada y si pantalla, operación
            // y par del catálogo están activos.
            var operations = await _userModuleOperationRepository.Query()
                .Where(x => x.UserId == userId
                    && x.IsActive
                    && x.UserModule.IsActive && !x.UserModule.IsDeleted
                    && x.ModuleOperation.IsActive && !x.ModuleOperation.IsDeleted
                    && x.ModuleOperation.Module.IsActive && !x.ModuleOperation.Module.IsDeleted
                    && x.ModuleOperation.Operation.IsActive && !x.ModuleOperation.Operation.IsDeleted)
                .Select(x => new { x.ModuleCode, x.OperationCode })
                .ToListAsync(cancellationToken);

            var granted = new HashSet<string>(modules, StringComparer.OrdinalIgnoreCase);
            foreach (var operation in operations)
                granted.Add(PermissionRules.Compose(operation.ModuleCode, operation.OperationCode));

            return granted;
        }
    }
}
