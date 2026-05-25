using Apps.Template.Api.AppDomain.Entities.Security;

namespace Apps.Template.Api.Business.Services.Interfaces.Security
{
    public interface IUserPermissionService
    {
        Task<bool> UserModuleExistsAsync(int userId, string moduleCode,
            CancellationToken cancellationToken = default);

        Task<UserModuleEntity?> GetUserModuleAsync(int userId, string moduleCode,
            CancellationToken cancellationToken = default);

        Task<bool> UserModuleOperationExistsAsync(int userId, string moduleCode, string operationCode,
            CancellationToken cancellationToken = default);

        Task<UserModuleEntity> SaveModuleToUserAsync(UserModuleEntity entity,
            CancellationToken cancellationToken = default);

        Task<UserModuleEntity> UpdateModuleToUserAsync(UserModuleEntity entity,
            CancellationToken cancellationToken = default);

        Task<UserModuleOperationEntity> SaveOperationToUserAsync(UserModuleOperationEntity entity,
            CancellationToken cancellationToken = default);

        Task<UserModuleOperationEntity> UpdateOperationToUserAsync(UserModuleOperationEntity entity,
            CancellationToken cancellationToken = default);

        Task<List<string>> GetModuleCodesByUserAsync(int userId, 
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Los trae todos, se usa para armar la jerarquia
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<List<UserModuleOperationEntity>> GetUserModuleOperationsAsync(int userId,
            CancellationToken cancellationToken = default);

        Task<UserModuleOperationEntity?> GetUserModuleOperationsAsync(int userId, string moduleCode, string operationCode,
            CancellationToken cancellationToken = default);


    }
}
