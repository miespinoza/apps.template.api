using Apps.Template.Api.Business.Contracts;

namespace Apps.Template.Api.Business.UseCases.RRHH.Employee.CreateEmployee
{
    public class CreateEmployeeInteractor : Interactor<CreateEmployeeInputDTO, CreateEmployeeOutputDTO>
    {
        public CreateEmployeeInteractor(
            IRequestValidator<CreateEmployeeInputDTO, CreateEmployeeOutputDTO> validator,
            ICreateEmployeeInputPort inputPort)
            : base(validator, inputPort)
        {
        }

        /// <summary>Solo Validator, InputPort e Interactor. Los Services van en Extensions/DependencyInjection.cs.</summary>
        public static IServiceCollection AddDependency(IServiceCollection services)
        {
            services.AddScoped<IRequestValidator<CreateEmployeeInputDTO, CreateEmployeeOutputDTO>, CreateEmployeeValidator>();
            services.AddScoped<ICreateEmployeeInputPort, CreateEmployeeInputPort>();
            services.AddScoped<CreateEmployeeInteractor>();

            return services;
        }
    }
}
