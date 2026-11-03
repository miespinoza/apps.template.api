using Apps.Template.Api.Business.Contracts;
using Apps.Template.Api.Business.Rules.Security;
using Apps.Template.Api.Business.Services.Interfaces.Security;
using Apps.Template.Api.Business.UseCases.Security.Modules.GetAllModules;
using Apps.Template.Api.Business.UseCases.Security.Operations.GetAllOperations;
using Apps.Template.Api.Common.Exceptions;

namespace Apps.Template.Api.Business.UseCases.Security.Modules.GetModuleByCode
{
    public interface IGetModuleByCodeInputPort : IInputPort<ByCodeInputDTO<GetModuleOutputDTO>, GetModuleOutputDTO>
    {
    }

    public class GetModuleByCodeInputPort : IGetModuleByCodeInputPort
    {
        public const string ModuleNotFoundMessage = "No se encontró el módulo indicado.";

        private readonly IModuleService _moduleService;
        private readonly IOperationService _operationService;

        public GetModuleByCodeInputPort(IModuleService moduleService, IOperationService operationService)
        {
            _moduleService = moduleService;
            _operationService = operationService;
        }

        public async Task<GetModuleOutputDTO> ExecuteAsync(ByCodeInputDTO<GetModuleOutputDTO> input,
            CancellationToken cancellationToken = default)
        {
            var module = await _moduleService.GetByCodeAsync(PermissionRules.NormalizeCode(input.Code), cancellationToken)
                ?? throw new NotFoundException(ModuleNotFoundMessage);

            var operationCodes = module.ModuleOperations
                .Where(x => x.IsActive)
                .Select(x => x.OperationCode)
                .ToList();

            var operations = await _operationService.GetActiveByCodesAsync(operationCodes, cancellationToken);

            return new GetModuleOutputDTO
            {
                Id = module.Id,
                Code = module.Code,
                ParentCode = module.ParentCode,
                Name = module.Name,
                Title = module.Title,
                Subtitle = module.Subtitle,
                Description = module.Description,
                Icon = module.Icon,
                Type = module.Type,
                Url = module.Url,
                Order = module.Order,
                IsActive = module.IsActive,
                OperationCodes = operations
                    .OrderBy(x => x.Name)
                    .Select(x => new GetOperationOutputDTO
                    {
                        Id = x.Id,
                        Code = x.Code,
                        Name = x.Name,
                        IsActive = x.IsActive
                    })
                    .ToList()
            };
        }
    }
}
