using Apps.Template.Api.AppDomain.Entities.Security;

namespace Apps.Template.Api.Business.Services.Interfaces.Security
{
    public interface IUserService
    {
        /// <summary>El usuario existe y está activo.</summary>
        Task<bool> ExistsByIdAsync(int userId, CancellationToken cancellationToken = default);

        /// <summary>Incluye los borrados: el índice único de Username también los cuenta.</summary>
        Task<bool> ExistsByUsernameAsync(string username, CancellationToken cancellationToken = default);

        /// <summary>El colaborador ya tiene un usuario (índice único: un colaborador, un usuario).</summary>
        Task<bool> ExistsByEmployeeIdAsync(int employeeId, CancellationToken cancellationToken = default);

        Task<UserEntity> CreateAsync(UserEntity entity, CancellationToken cancellationToken = default);
    }
}
