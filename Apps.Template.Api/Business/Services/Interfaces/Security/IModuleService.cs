using Apps.Template.Api.AppDomain.Entities.Security;

namespace Apps.Template.Api.Business.Services.Interfaces.Security
{
    public interface IModuleService
    {
        Task<ModuleEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        /// <summary>Módulo por código (ya normalizado), con sus pares del catálogo no borrados.</summary>
        Task<ModuleEntity?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);

        /// <summary>Incluye los borrados: el índice único de Code también los cuenta.</summary>
        Task<bool> ExistsByCodeAsync(string code, int? excludeId = null, CancellationToken cancellationToken = default);

        /// <summary>El módulo existe y no está borrado (puede estar inactivo).</summary>
        Task<bool> ExistsAsync(string code, CancellationToken cancellationToken = default);

        /// <summary>
        /// <c>true</c> si poner <paramref name="parentCode"/> como padre de <paramref name="code"/> forma un
        /// ciclo: el padre es el mismo módulo o uno de sus descendientes.
        /// </summary>
        Task<bool> CreatesCycleAsync(string code, string parentCode, CancellationToken cancellationToken = default);

        Task<List<ModuleEntity>> GetAllAsync(CancellationToken cancellationToken = default);

        Task<List<ModuleEntity>> GetAllWithOperationsAsync(CancellationToken cancellationToken = default);

        /// <summary>Pares del catálogo del módulo, incluidos los borrados, para reactivarlos en lugar de duplicarlos.</summary>
        Task<List<ModuleOperationEntity>> GetModuleOperationsIncludingDeletedAsync(string moduleCode,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Guarda el módulo y los pares del catálogo que cambiaron (nuevos, reactivados o dados de baja)
        /// en una sola transacción.
        /// </summary>
        Task<ModuleEntity> SaveAsync(ModuleEntity module, IReadOnlyCollection<ModuleOperationEntity> changedOperations,
            CancellationToken cancellationToken = default);
    }
}
