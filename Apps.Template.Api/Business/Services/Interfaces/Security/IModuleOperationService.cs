using Apps.Template.Api.AppDomain.Entities.Security;

namespace Apps.Template.Api.Business.Services.Interfaces.Security
{
    public interface IModuleOperationService
    {
        Task<bool> ExistsAsync(string moduleCode, string operationCode,
            CancellationToken cancellationToken = default);

        Task<ModuleOperationEntity> CreateAsync(ModuleOperationEntity entity,
            CancellationToken cancellationToken = default);

        Task<List<ModuleOperationEntity>> GetByModuleCodeAsync(string moduleCode,
            CancellationToken cancellationToken = default);
        
        Task DeleteAsync(ModuleOperationEntity entity,
            CancellationToken cancellationToken = default);
    }
}
