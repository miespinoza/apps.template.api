using Apps.Template.Api.Business.Contracts;
using Apps.Template.Api.Business.Services.Implementations.RRHH.Employee;
using Apps.Template.Api.Business.Services.Interfaces.RRHH.Employee;

namespace Apps.Template.Api.Business.UseCases.RRHH.Employee.CreateEmployee
{
    public class CreateEmployeeInteractor
        : Interactor<CreateEmployeeInputDTO, CreateEmployeeOutputDTO>
    {
        public CreateEmployeeInteractor(
            IRequestValidator<CreateEmployeeInputDTO, CreateEmployeeOutputDTO> validator,
            ICreateEmployeeInputPort inputPort)
            : base(validator, inputPort)
        {
        }

        public static IServiceCollection AddDependency(IServiceCollection services)
        {
            services.AddScoped<IEmployeeService, EmployeeService>();
            services.AddScoped<IRequestValidator<CreateEmployeeInputDTO, CreateEmployeeOutputDTO>, CreateEmployeeValidator>();
            services.AddScoped<ICreateEmployeeInputPort, CreateEmployeeInputPort>();
            services.AddScoped<CreateEmployeeInteractor>();

            return services;
        }
    }
}
