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

        public OperationService(
            IBaseRepository<OperationEntity> repository,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }
        public async Task<bool> ExistsByCodeAsync(string code, int? excludeId = null, CancellationToken cancellationToken = default)
        {
            return await _repository.Query()
                .AnyAsync(x =>
                    x.Code == code &&
                    (!excludeId.HasValue || x.Id != excludeId.Value),
                    cancellationToken);
        }

        public async Task<List<OperationEntity>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _repository.Query()
                .Where(x => x.IsActive)
                .OrderBy(x => x.Name)
                .ToListAsync(cancellationToken);
        }

        public async Task<OperationEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _repository.Query()
                .FirstOrDefaultAsync(x => 
                    x.Id == id, 
                    cancellationToken);
        }

        public async Task<List<OperationEntity>> GetOperationsByCodes(List<string> codes,
            CancellationToken cancellationToken = default)
        {
            if (codes is null || !codes.Any())
                return new();

            var normalizedCodes = codes
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x.Trim().ToUpper())
                .Distinct()
                .ToList();

            return await _repository.Query()
                .Where(x => normalizedCodes.Contains(x.Code.Trim().ToUpper()) && 
                            x.IsActive)
                .ToListAsync(cancellationToken);
        }

        public async Task<OperationEntity> SaveAsync(OperationEntity entity, CancellationToken cancellationToken = default)
        {
            if (entity.Id <= 0)
            {
                await _repository.AddAsync(entity, cancellationToken);
            }
            else
            {
                _repository.Update(entity);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return entity;
        }
    }
}
