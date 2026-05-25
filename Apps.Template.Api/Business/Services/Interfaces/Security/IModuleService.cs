using Apps.Template.Api.AppDomain.Entities.Security;

namespace Apps.Template.Api.Business.Services.Interfaces.Security
{
    public interface IModuleService
    {
        Task<ModuleEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<ModuleEntity?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);
        Task<bool> ExistsByCodeAsync(string code, int? excludeId = null, CancellationToken cancellationToken = default);
        Task<ModuleEntity> SaveAsync(ModuleEntity entity, CancellationToken cancellationToken = default);

        Task<List<ModuleEntity>> GetAllAsync(CancellationToken cancellationToken);
        Task<List<ModuleEntity>> GetAllWithOperationsAsync(CancellationToken cancellationToken);
    }
}
