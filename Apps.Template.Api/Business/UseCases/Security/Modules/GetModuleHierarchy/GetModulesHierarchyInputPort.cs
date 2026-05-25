using Apps.Template.Api.AppDomain.Entities.Security;
using Apps.Template.Api.Business.Contracts;
using Apps.Template.Api.Business.Services.Interfaces.Security;

namespace Apps.Template.Api.Business.UseCases.Security.Modules.GetModuleHierarchy
{
    public interface IGetModulesHierarchyInputPort : IInputPort<EmptyInputDTO<GetModulesHierarchyOutputDTO>, GetModulesHierarchyOutputDTO>
    {

    }
    public class GetModulesHierarchyInputPort : IGetModulesHierarchyInputPort
    {
        private readonly IModuleService _moduleService;
        private readonly IOperationService _operationService;

        public GetModulesHierarchyInputPort(IModuleService moduleService, IOperationService operationService)
        {
            _moduleService = moduleService;
            _operationService = operationService;
        }

        public async Task<GetModulesHierarchyOutputDTO> ExecuteAsync(EmptyInputDTO<GetModulesHierarchyOutputDTO> input, 
            CancellationToken cancellationToken = default)
        {
            List<ModuleEntity> modules = await _moduleService.GetAllWithOperationsAsync(cancellationToken);

            List<OperationEntity> operations = await _operationService.GetAllAsync(cancellationToken);

            List<GetModuleHierarchyItemOutputDTO> modulesHierarchy = BuildHierarchy(modules, operations);

            return new GetModulesHierarchyOutputDTO
            {
                Modules = modulesHierarchy
            };
        }

        private static List<GetModuleHierarchyItemOutputDTO> BuildHierarchy(
        List<ModuleEntity> modules, List<OperationEntity> operations)
        {
            var operationsByCode = operations
                .ToDictionary(x => x.Code);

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
