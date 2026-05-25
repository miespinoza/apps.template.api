using Apps.Template.Api.Business.Contracts;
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
        private readonly IModuleService _moduleService;
        private readonly IOperationService _operationService;

        public GetModuleByCodeInputPort (IModuleService moduleService, IOperationService operationService)
        {
            _moduleService = moduleService;
            _operationService = operationService;
        }

        public async Task<GetModuleOutputDTO> ExecuteAsync(ByCodeInputDTO<GetModuleOutputDTO> input, 
            CancellationToken cancellationToken = default)
        {
            var code = input.Code.Trim().ToUpper();

            var module = await _moduleService.GetByCodeAsync(code, cancellationToken);

            if (module is null)
                throw new NotFoundException("No se encontró el módulo.");

            var operations = await _operationService
                .GetOperationsByCodes([.. module.ModuleOperations.Select(o => o.OperationCode)]);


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
                OperationCodes = operations.Select(x => new GetOperationOutputDTO
                {
                    Id = x.Id,
                    Code = x.Code,
                    Name = x.Name,
                    IsActive = x.IsActive
                }).ToList(),
            };
        }
    }
}
