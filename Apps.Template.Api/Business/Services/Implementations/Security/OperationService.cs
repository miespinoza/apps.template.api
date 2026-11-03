using Apps.Template.Api.AppDomain.Entities.Security;
using Apps.Template.Api.Business.Services.Interfaces.Security;
using Apps.Template.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Apps.Template.Api.Business.Services.Implementations.Security
{
    public class OperationService : IOperationService
    {
        private readonly IBaseRepository<OperationEntity> _repository;
        private readonly IUnitOfWork _unitOfWork;

        public OperationService(IBaseRepository<OperationEntity> repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public Task<OperationEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
            => _repository.Query().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        public Task<bool> ExistsByCodeAsync(string code, int? excludeId = null, CancellationToken cancellationToken = default)
            => _repository.QueryUnfiltered()
                .AnyAsync(x => x.Code == code && (!excludeId.HasValue || x.Id != excludeId.Value), cancellationToken);

        public Task<bool> ExistsAsync(string code, CancellationToken cancellationToken = default)
            => _repository.Query().AnyAsync(x => x.Code == code, cancellationToken);

        public Task<List<OperationEntity>> GetAllAsync(CancellationToken cancellationToken = default)
            => _repository.Query()
                .Where(x => x.IsActive)
                .OrderBy(x => x.Name)
                .ToListAsync(cancellationToken);

        public async Task<List<OperationEntity>> GetActiveByCodesAsync(IReadOnlyCollection<string> codes,
            CancellationToken cancellationToken = default)
        {
            if (codes.Count == 0)
                return [];

            // Los códigos se guardan normalizados: se compara la columna tal cual para que use el índice.
            return await _repository.Query()
                .Where(x => codes.Contains(x.Code) && x.IsActive)
                .ToListAsync(cancellationToken);
        }

        public async Task<OperationEntity> SaveAsync(OperationEntity entity, CancellationToken cancellationToken = default)
        {
            if (entity.Id <= 0)
                await _repository.AddAsync(entity, cancellationToken);
            else
                _repository.Update(entity);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return entity;
        }
    }
}
