using Apps.Template.Api.AppDomain.Entities.Security;
using Apps.Template.Api.Business.Services.Interfaces.Security;
using Apps.Template.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Apps.Template.Api.Business.Services.Implementations.Security
{
    public class ModuleOperationService : IModuleOperationService
    {
        private readonly IReadonlyRepository<ModuleOperationEntity> _repository;

        public ModuleOperationService(IReadonlyRepository<ModuleOperationEntity> repository)
        {
            _repository = repository;
        }

        public Task<bool> ExistsActiveAsync(string moduleCode, string operationCode, CancellationToken cancellationToken = default)
            => _repository.Query()
                .AnyAsync(x => x.ModuleCode == moduleCode && x.OperationCode == operationCode && x.IsActive, cancellationToken);
    }
}
