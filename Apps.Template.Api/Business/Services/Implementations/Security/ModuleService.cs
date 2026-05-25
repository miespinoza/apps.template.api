using Apps.Template.Api.AppDomain.Entities.Security;
using Apps.Template.Api.Business.Services.Interfaces.Security;
using Apps.Template.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Apps.Template.Api.Business.Services.Implementations.Security
{
    public class ModuleService : IModuleService
    {
        private readonly IBaseRepository<ModuleEntity> _repository;
        private readonly IUnitOfWork _unitOfWork;

        public ModuleService(IBaseRepository<ModuleEntity> repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> ExistsByCodeAsync(string code, int? excludeId = null, CancellationToken cancellationToken = default)
        {
            return await _repository.Query()
                .AnyAsync(x => x.Code == code && 
                         (!excludeId.HasValue || x.Id != excludeId.Value), 
                cancellationToken);
        }

        public async Task<List<ModuleEntity>> GetAllAsync(CancellationToken cancellationToken)
        {
            return await _repository.Query()
                .Where(x => x.IsActive)
                .OrderBy(x => x.Order)
                .ThenBy(x => x.Title)
                .ToListAsync(cancellationToken);
        }

        public async Task<List<ModuleEntity>> GetAllWithOperationsAsync(CancellationToken cancellationToken)
        {
            return await _repository.Query()
                .Include(x => x.ModuleOperations)
                .Where(x => x.IsActive)
                .OrderBy(x => x.Order)
                .ThenBy(x => x.Title)
                .ToListAsync(cancellationToken);
        }

        public async Task<ModuleEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _repository.Query()
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }

        public async Task<ModuleEntity?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
        {
            return await _repository.Query()
                .Include(x => x.ModuleOperations)
                .FirstOrDefaultAsync(
                    x => x.Code.Trim().ToUpper() == code,
                    cancellationToken
                );
        }

        public async Task<ModuleEntity> SaveAsync(ModuleEntity entity, CancellationToken cancellationToken = default)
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
