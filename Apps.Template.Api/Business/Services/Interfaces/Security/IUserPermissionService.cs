using Apps.Template.Api.AppDomain.Entities.Security;

namespace Apps.Template.Api.Business.Services.Interfaces.Security
{
    /// <summary>Asignación de pantallas y operaciones a usuarios.</summary>
    public interface IUserPermissionService
    {
        /// <summary>La pantalla está asignada al usuario y activa.</summary>
        Task<bool> IsModuleAssignedAsync(int userId, string moduleCode, CancellationToken cancellationToken = default);

        /// <summary>La operación está asignada al usuario y activa.</summary>
        Task<bool> IsOperationAssignedAsync(int userId, string moduleCode, string operationCode,
            CancellationToken cancellationToken = default);

        /// <summary>La asignación de la pantalla, incluida la borrada, para reactivarla en lugar de duplicarla.</summary>
        Task<UserModuleEntity?> GetUserModuleIncludingDeletedAsync(int userId, string moduleCode,
            CancellationToken cancellationToken = default);

        /// <summary>La asignación de la operación, incluida la borrada, para reactivarla en lugar de duplicarla.</summary>
        Task<UserModuleOperationEntity?> GetUserModuleOperationIncludingDeletedAsync(int userId, string moduleCode,
            string operationCode, CancellationToken cancellationToken = default);

        /// <summary>Operaciones activas del usuario sobre una pantalla (para darlas de baja junto con ella).</summary>
        Task<List<UserModuleOperationEntity>> GetActiveUserModuleOperationsAsync(int userId, string moduleCode,
            CancellationToken cancellationToken = default);

        /// <summary>Guarda la asignación de la pantalla y las de sus operaciones que cambiaron, en una sola transacción.</summary>
        Task SaveUserModuleAsync(UserModuleEntity userModule, IReadOnlyCollection<UserModuleOperationEntity> changedOperations,
            CancellationToken cancellationToken = default);

        Task SaveUserModuleOperationAsync(UserModuleOperationEntity userModuleOperation,
            CancellationToken cancellationToken = default);
    }
}
