using Apps.Template.Api.AppDomain.Entities.Security;
using Apps.Template.Api.Business.Services.Interfaces.Security;
using Apps.Template.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Apps.Template.Api.Business.Services.Implementations.Security
{
    public class ModuleService : IModuleService
    {
        private readonly IBaseRepository<ModuleEntity> _repository;
        private readonly IBaseRepository<ModuleOperationEntity> _moduleOperationRepository;
        private readonly IUnitOfWork _unitOfWork;

        public ModuleService(
            IBaseRepository<ModuleEntity> repository,
            IBaseRepository<ModuleOperationEntity> moduleOperationRepository,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _moduleOperationRepository = moduleOperationRepository;
            _unitOfWork = unitOfWork;
        }

        public Task<ModuleEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
            => _repository.Query().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        public Task<ModuleEntity?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
            => _repository.Query()
                .Include(x => x.ModuleOperations)
                .FirstOrDefaultAsync(x => x.Code == code, cancellationToken);

        public Task<bool> ExistsByCodeAsync(string code, int? excludeId = null, CancellationToken cancellationToken = default)
            => _repository.QueryUnfiltered()
                .AnyAsync(x => x.Code == code && (!excludeId.HasValue || x.Id != excludeId.Value), cancellationToken);

        public Task<bool> ExistsAsync(string code, CancellationToken cancellationToken = default)
            => _repository.Query().AnyAsync(x => x.Code == code, cancellationToken);

        public async Task<bool> CreatesCycleAsync(string code, string parentCode, CancellationToken cancellationToken = default)
        {
            // El árbol de módulos es chico: se recorre en memoria hacia arriba desde el padre propuesto.
            var parents = await _repository.QueryUnfiltered()
                .Select(x => new { x.Code, x.ParentCode })
                .ToDictionaryAsync(x => x.Code, x => x.ParentCode, cancellationToken);

            var visited = new HashSet<string>();
            string? current = parentCode;

            while (current is not null && visited.Add(current))
            {
                if (current == code)
                    return true;

                parents.TryGetValue(current, out current);
            }

            return false;
        }

        public Task<List<ModuleEntity>> GetAllAsync(CancellationToken cancellationToken = default)
            => _repository.Query()
                .Where(x => x.IsActive)
                .OrderBy(x => x.Order).ThenBy(x => x.Title)
                .ToListAsync(cancellationToken);

        public Task<List<ModuleEntity>> GetAllWithOperationsAsync(CancellationToken cancellationToken = default)
            => _repository.Query()
                .Include(x => x.ModuleOperations)
                .Where(x => x.IsActive)
                .OrderBy(x => x.Order).ThenBy(x => x.Title)
                .ToListAsync(cancellationToken);

        public Task<List<ModuleOperationEntity>> GetModuleOperationsIncludingDeletedAsync(string moduleCode,
            CancellationToken cancellationToken = default)
            => _moduleOperationRepository.QueryUnfiltered()
                .Where(x => x.ModuleCode == moduleCode)
                .ToListAsync(cancellationToken);

        public async Task<ModuleEntity> SaveAsync(ModuleEntity module, IReadOnlyCollection<ModuleOperationEntity> changedOperations,
            CancellationToken cancellationToken = default)
        {
            if (module.Id <= 0)
                await _repository.AddAsync(module, cancellationToken);
            else
                _repository.Update(module);

            foreach (var operation in changedOperations)
            {
                if (operation.Id <= 0)
                    await _moduleOperationRepository.AddAsync(operation, cancellationToken);
                else
                    _moduleOperationRepository.Update(operation);
            }

            // Un solo SaveChanges: EF inserta el módulo antes que sus pares (dependen de Code).
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return module;
        }
    }
}
