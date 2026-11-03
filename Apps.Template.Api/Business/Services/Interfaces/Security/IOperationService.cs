using Apps.Template.Api.AppDomain.Entities.Security;

namespace Apps.Template.Api.Business.Services.Interfaces.Security
{
    public interface IOperationService
    {
        Task<OperationEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        /// <summary>Incluye las borradas: el índice único de Code también las cuenta.</summary>
        Task<bool> ExistsByCodeAsync(string code, int? excludeId = null, CancellationToken cancellationToken = default);

        /// <summary>La operación existe y no está borrada (puede estar inactiva).</summary>
        Task<bool> ExistsAsync(string code, CancellationToken cancellationToken = default);

        Task<List<OperationEntity>> GetAllAsync(CancellationToken cancellationToken = default);

        /// <summary>Operaciones activas cuyos códigos (ya normalizados) están en la lista.</summary>
        Task<List<OperationEntity>> GetActiveByCodesAsync(IReadOnlyCollection<string> codes, CancellationToken cancellationToken = default);

        Task<OperationEntity> SaveAsync(OperationEntity entity, CancellationToken cancellationToken = default);
    }
}
