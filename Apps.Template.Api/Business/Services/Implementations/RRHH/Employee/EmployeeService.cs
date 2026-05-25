using Apps.Template.Api.AppDomain.Entities.RRHH;
using Apps.Template.Api.Business.Services.Interfaces.RRHH.Employee;
using Apps.Template.Api.Business.UseCases.RRHH.Employee.CreateEmployee;
using Apps.Template.Api.Repositories.Implementations;
using Apps.Template.Api.Repositories.Interfaces;

namespace Apps.Template.Api.Business.Services.Implementations.RRHH.Employee
{
    public partial class EmployeeService : IEmployeeService
    {
        private readonly IBaseRepository<EmployeeEntity> _repository;
        private readonly IUnitOfWork _unitOfWork;

        public EmployeeService(
            IBaseRepository<EmployeeEntity> repository,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<EmployeeEntity> CreateAsync(CreateEmployeeInputDTO input, CancellationToken cancellationToken = default)
        {
            var entity = new EmployeeEntity
            {
                EmployeeCode = input.EmployeeCode,
                Fullname = input.Fullname,
                Email = input.Email,
                CreatedAt = DateTime.UtcNow,
                IsDeleted = false
            };

            await _repository.AddAsync(entity, cancellationToken);
            
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return entity;
        }
    }
}
