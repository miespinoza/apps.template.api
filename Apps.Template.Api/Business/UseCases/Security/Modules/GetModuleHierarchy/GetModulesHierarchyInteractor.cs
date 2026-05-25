using Apps.Template.Api.Business.Contracts;

namespace Apps.Template.Api.Business.UseCases.Security.Modules.GetModuleHierarchy
{
    public class GetModulesHierarchyInteractor : Interactor<EmptyInputDTO<GetModulesHierarchyOutputDTO>, GetModulesHierarchyOutputDTO>
    {
        public GetModulesHierarchyInteractor(
            IRequestValidator<EmptyInputDTO<GetModulesHierarchyOutputDTO>, GetModulesHierarchyOutputDTO> validator,
            IGetModulesHierarchyInputPort inputPort)
            : base(validator, inputPort)
        {
        }

        public static IServiceCollection AddDependency(IServiceCollection services)
        {
            services.AddScoped<
                IRequestValidator<EmptyInputDTO<GetModulesHierarchyOutputDTO>, GetModulesHierarchyOutputDTO>,
                EmptyRequestValidator<EmptyInputDTO<GetModulesHierarchyOutputDTO>, GetModulesHierarchyOutputDTO>>();
            services.AddScoped<IGetModulesHierarchyInputPort, GetModulesHierarchyInputPort>();
            services.AddScoped<GetModulesHierarchyInteractor>();

            return services;
        }
    }
}
