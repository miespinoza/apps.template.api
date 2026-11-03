using Apps.Template.Api.Business.Contracts;
using Apps.Template.Api.Business.Services.Interfaces.Security;
using Apps.Template.Api.Business.UseCases.Security.Modules.Shared;

namespace Apps.Template.Api.Business.UseCases.Security.Modules.GetModuleHierarchy
{
    public interface IGetModulesHierarchyInputPort : IInputPort<EmptyInputDTO<GetModulesHierarchyOutputDTO>, GetModulesHierarchyOutputDTO>
    {
    }

    /// <summary>Catálogo completo de módulos activos en árbol, con todas sus operaciones.</summary>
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
            var modules = await _moduleService.GetAllWithOperationsAsync(cancellationToken);
            var operations = await _operationService.GetAllAsync(cancellationToken);

            return new GetModulesHierarchyOutputDTO
            {
                Modules = ModuleHierarchyBuilder.Build(modules, operations, _ => true, _ => true)
            };
        }
    }
}
