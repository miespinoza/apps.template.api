using Apps.Template.Api.Business.Contracts;
using Apps.Template.Api.Business.Services.Interfaces.Security;
using static Apps.Template.Api.Security.Authorization.Permissions;

namespace Apps.Template.Api.Business.UseCases.Security.Modules.GetAllModules
{
    public interface IGetAllModulesInputPort : IInputPort<EmptyInputDTO<GetAllModulesOutputDTO>, GetAllModulesOutputDTO>
    {
    }

    public class GetAllModulesInputPort : IGetAllModulesInputPort
    {
        private readonly IModuleService _moduleService;

        public GetAllModulesInputPort(IModuleService moduleService)
        {
            _moduleService = moduleService;
        }

        public async Task<GetAllModulesOutputDTO> ExecuteAsync(EmptyInputDTO<GetAllModulesOutputDTO> input, CancellationToken cancellationToken = default)
        {
            var modules = await _moduleService.GetAllAsync(cancellationToken).ConfigureAwait(false);

            return new GetAllModulesOutputDTO
            {
                Items = modules.Select(x => new GetModuleOutputDTO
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
                    IsActive = x.IsActive
                }).ToList()
            };
        }
    }
}
