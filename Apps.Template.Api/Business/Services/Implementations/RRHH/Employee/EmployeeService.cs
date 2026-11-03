using Apps.Template.Api.AppDomain.Entities.RRHH;
using Apps.Template.Api.Business.Services.Interfaces.RRHH.Employee;
using Apps.Template.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Apps.Template.Api.Business.Services.Implementations.RRHH.Employee
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IBaseRepository<EmployeeEntity> _repository;
        private readonly IUnitOfWork _unitOfWork;

        public EmployeeService(IBaseRepository<EmployeeEntity> repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public Task<bool> ExistsByIdAsync(int id, CancellationToken cancellationToken = default)
            => _repository.Query().AnyAsync(x => x.Id == id, cancellationToken);

        public Task<bool> ExistsByCodeAsync(string employeeCode, CancellationToken cancellationToken = default)
            => _repository.Query().AnyAsync(x => x.EmployeeCode == employeeCode, cancellationToken);

        public Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default)
            => _repository.Query().AnyAsync(x => x.Email == email, cancellationToken);

        public async Task<EmployeeEntity> CreateAsync(EmployeeEntity entity, CancellationToken cancellationToken = default)
        {
            await _repository.AddAsync(entity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return entity;
        }
    }
}
