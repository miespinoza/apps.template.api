using Apps.Template.Api.AppDomain.Entities.Security;
using Apps.Template.Api.Business.Services.Interfaces.Security;
using Apps.Template.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Apps.Template.Api.Business.Services.Implementations.Security
{
    public class ModuleOperationService : IModuleOperationService
    {
        private readonly IBaseRepository<ModuleOperationEntity> _repository;
        private readonly IUnitOfWork _unitOfWork;

        public ModuleOperationService(IBaseRepository<ModuleOperationEntity> repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<ModuleOperationEntity> CreateAsync(ModuleOperationEntity entity, CancellationToken cancellationToken = default)
        {
            await _repository.AddAsync(entity, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return entity;
        }

        public async Task DeleteAsync(ModuleOperationEntity entity, CancellationToken cancellationToken = default)
        {
            entity.IsDeleted = true;
            
            _repository.Update(entity);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task<bool> ExistsAsync(string moduleCode, string operationCode, CancellationToken cancellationToken = default)
        {
            moduleCode = moduleCode.Trim().ToUpper();
            operationCode = operationCode.Trim().ToUpper();

            return await _repository.Query()
                .AnyAsync(x => x.ModuleCode == moduleCode && 
                          x.OperationCode == operationCode, 
                          cancellationToken);
        }

        public async Task<List<ModuleOperationEntity>> GetByModuleCodeAsync(string moduleCode, CancellationToken cancellationToken = default)
        {
            var normalizedModuleCode = moduleCode.Trim().ToUpper();

            return await _repository.Query()
                .Where(x => x.ModuleCode == normalizedModuleCode && x.IsActive)
                .OrderBy(x => x.OperationCode)
                .ToListAsync(cancellationToken);
        }
    }
}
