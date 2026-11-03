using Apps.Template.Api.Business.Contracts;
using Apps.Template.Api.Business.Rules.Security;
using Apps.Template.Api.Business.Services.Interfaces.Security;
using Apps.Template.Api.Business.UseCases.Security.Modules.GetModuleHierarchy;
using Apps.Template.Api.Business.UseCases.Security.Modules.Shared;
using Apps.Template.Api.Security.CurrentUser;
using Apps.Template.Api.Security.Permissions;

namespace Apps.Template.Api.Business.UseCases.Security.Modules.GetModuleHierarchyByUserLogged
{
    public interface IGetModulesHierarchyByUserLoggedInputPort : IInputPort<EmptyInputDTO<GetModulesHierarchyOutputDTO>, GetModulesHierarchyOutputDTO>
    {
    }

    /// <summary>
    /// Menú del usuario en sesión: las pantallas y operaciones que le conceden permiso, con la misma
    /// regla que usa <c>[HasPermission]</c> (IPermissionService). Así el menú nunca muestra algo que la
    /// API le negaría, ni oculta algo que le permitiría.
    /// </summary>
    public class GetModulesHierarchyByUserLoggedInputPort : IGetModulesHierarchyByUserLoggedInputPort
    {
        private readonly IModuleService _moduleService;
        private readonly IOperationService _operationService;
        private readonly IPermissionService _permissionService;
        private readonly ICurrentUserService _currentUserService;

        public GetModulesHierarchyByUserLoggedInputPort(
            IModuleService moduleService,
            IOperationService operationService,
            IPermissionService permissionService,
            ICurrentUserService currentUserService)
        {
            _moduleService = moduleService;
            _operationService = operationService;
            _permissionService = permissionService;
            _currentUserService = currentUserService;
        }

        public async Task<GetModulesHierarchyOutputDTO> ExecuteAsync(EmptyInputDTO<GetModulesHierarchyOutputDTO> input,
            CancellationToken cancellationToken = default)
        {
            // El endpoint exige sesión: sin UserId el token está mal formado (error del servidor, no del usuario).
            var userId = _currentUserService.UserId
                ?? throw new InvalidOperationException("El token de la sesión no trae el claim UserId.");

            var modules = await _moduleService.GetAllWithOperationsAsync(cancellationToken);
            var operations = await _operationService.GetAllAsync(cancellationToken);
            var granted = await _permissionService.GetGrantedPermissionsAsync(userId, cancellationToken);

            // ADMIN.FULL_ACCESS y los desarrolladores ven todo, igual que en la autorización.
            var seesEverything = _currentUserService.IsDeveloper || PermissionRules.HasFullAccess(granted);

            return new GetModulesHierarchyOutputDTO
            {
                Modules = ModuleHierarchyBuilder.Build(
                    modules,
                    operations,
                    includeModule: code => seesEverything || granted.Contains(code),
                    includeOperation: permission => seesEverything || granted.Contains(permission))
            };
        }
    }
}
