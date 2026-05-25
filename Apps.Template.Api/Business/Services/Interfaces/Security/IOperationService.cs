using Apps.Template.Api.AppDomain.Entities.Security;

namespace Apps.Template.Api.Business.Services.Interfaces.Security
{
    public interface IOperationService
    {
        Task<OperationEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<bool> ExistsByCodeAsync(string code, int? excludeId = null,
            CancellationToken cancellationToken = default);

        Task<OperationEntity> SaveAsync(OperationEntity entity,
            CancellationToken cancellationToken = default);

        Task<List<OperationEntity>> GetAllAsync(CancellationToken cancellationToken = default);

        Task<List<OperationEntity>> GetOperationsByCodes(List<string> codes, CancellationToken cancellationToken = default);
    }
}
