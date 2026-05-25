using Apps.Template.Api.AppDomain.Entities.Security;
using Apps.Template.Api.Business.Contracts;
using Apps.Template.Api.Business.Services.Interfaces.Security;
using Apps.Template.Api.Business.UseCases.Security.Modules.GetModuleHierarchy;
using Apps.Template.Api.Common.Errors;
using Apps.Template.Api.Common.Exceptions;
using Apps.Template.Api.Security.CurrentUser;

namespace Apps.Template.Api.Business.UseCases.Security.Modules.GetModuleHierarchyByUserLogged
{
    public interface IGetModulesHierarchyByUserLoggedInputPort : IInputPort<EmptyInputDTO<GetModulesHierarchyOutputDTO>, GetModulesHierarchyOutputDTO>
    {

    }
    public class GetModulesHierarchyByUserLoggedInputPort : IGetModulesHierarchyByUserLoggedInputPort
    {
        private readonly IModuleService _moduleService;
        private readonly IUserPermissionService _userPermissionService;
        private readonly ICurrentUserService _currentUserService;
        private readonly IOperationService _operationService;

        public GetModulesHierarchyByUserLoggedInputPort(IModuleService moduleService, IUserPermissionService userPermissionService, 
            ICurrentUserService currentUserService, IOperationService operationService)
        {
            _moduleService = moduleService;
            _userPermissionService = userPermissionService;
            _currentUserService = currentUserService;
            _operationService = operationService;
        }

        public async Task<GetModulesHierarchyOutputDTO> ExecuteAsync(EmptyInputDTO<GetModulesHierarchyOutputDTO> input, CancellationToken cancellationToken = default)
        {
            if (!_currentUserService.IsAuthenticated || _currentUserService.UserId is null)
            {
                throw new BusinessException(
                    ErrorCodes.Unauthorized,
                    "Usuario no autenticado.");
            }

            var userId = _currentUserService.UserId.Value;

            var modules = await _moduleService.GetAllWithOperationsAsync(cancellationToken);

            var operations = await _operationService.GetAllAsync(cancellationToken);

            var userModuleCodes = await _userPermissionService.GetModuleCodesByUserAsync(userId,
                cancellationToken);

            var userPermissions = await _userPermissionService
                .GetUserModuleOperationsAsync(userId, cancellationToken);

            var allowedModules = modules
                .Where(x => userModuleCodes.Contains(x.Code))
                .ToList();

            var hierarchy = BuildHierarchyIncludingParents(modules, allowedModules, operations, userPermissions);

            return new GetModulesHierarchyOutputDTO
            {
                Modules = hierarchy
            };
        }

        private static List<GetModuleHierarchyItemOutputDTO> BuildHierarchyIncludingParents(
            List<ModuleEntity> allModules,
            List<ModuleEntity> allowedModules,
            List<OperationEntity> operations,
            List<UserModuleOperationEntity> userPermissions)
        {
            var selectedCodes = new HashSet<string>(
                allowedModules.Select(x => x.Code));

            var allByCode = allModules.ToDictionary(x => x.Code);

            foreach (var module in allowedModules)
            {
                var parentCode = module.ParentCode;

                while (!string.IsNullOrWhiteSpace(parentCode) &&
                       allByCode.TryGetValue(parentCode, out var parent))
                {
                    selectedCodes.Add(parent.Code);
                    parentCode = parent.ParentCode;
                }
            }

            var selectedModules = allModules
                .Where(x => selectedCodes.Contains(x.Code))
                .ToList();

            return BuildHierarchy(selectedModules, operations, userPermissions);
        }

        private static List<GetModuleHierarchyItemOutputDTO> BuildHierarchy(
            List<ModuleEntity> modules,
            List<OperationEntity> operations,
            List<UserModuleOperationEntity> userPermissions)
        {
            var operationsByCode = operations
                .Where(x => x.IsActive && !x.IsDeleted)
                .ToDictionary(x => x.Code);

            var userPermissionSet = userPermissions
                .Where(x => x.IsActive && !x.IsDeleted)
                .Select(x => $"{x.ModuleCode}.{x.OperationCode}")
                .ToHashSet();

            var lookup = modules
                .Select(x => new GetModuleHierarchyItemOutputDTO
                {
                    Id = x.Id,
                    Code = x.Code,
                    ParentCode = x.ParentCode,
                    Name = x.Name,
                    Title = x.Title,
                    Subtitle = x.Subtitle,
                    Description = x.Description,
                    Icon = x.Icon,
                    Type = x.Type,
                    Url = x.Url,
                    Order = x.Order,
                    IsActive = x.IsActive,
                    Operations = x.ModuleOperations
                    .Where(mo => mo.IsActive && !mo.IsDeleted)
                    .Where(mo => operationsByCode.ContainsKey(mo.OperationCode))
                    .Where(mo => userPermissionSet.Contains($"{x.Code}.{mo.OperationCode}"))
                    .Select(mo =>
                    {
                        var operation = operationsByCode[mo.OperationCode];

                        return new OperationItemsDTO
                        {
                            Code = operation.Code,
                            Name = operation.Name,
                            Permissions = $"{x.Code}.{operation.Code}"
                        };
                    })
                    .ToList()
                })
                .ToDictionary(x => x.Code);

            foreach (var item in lookup.Values)
            {
                if (!string.IsNullOrWhiteSpace(item.ParentCode) &&
                    lookup.TryGetValue(item.ParentCode, out var parent))
                {
                    parent.Children.Add(item);
                }
            }

            return lookup.Values
                .Where(x => string.IsNullOrWhiteSpace(x.ParentCode) ||
                            !lookup.ContainsKey(x.ParentCode))
                .OrderBy(x => x.Order)
                .ThenBy(x => x.Title)
                .ToList();
        }
    }
}
