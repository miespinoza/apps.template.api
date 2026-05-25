using Apps.Template.Api.Business.Contracts;
using Apps.Template.Api.Business.UseCases.Security.Modules.GetModuleHierarchy;

namespace Apps.Template.Api.Business.UseCases.Security.Modules.GetModuleHierarchyByUserLogged
{
    public class GetModulesHierarchyByUserLoggedInteractor 
        : Interactor<EmptyInputDTO<GetModulesHierarchyOutputDTO>, GetModulesHierarchyOutputDTO>
    {
        public GetModulesHierarchyByUserLoggedInteractor(
            IRequestValidator<EmptyInputDTO<GetModulesHierarchyOutputDTO>, GetModulesHierarchyOutputDTO> validator,
            IGetModulesHierarchyByUserLoggedInputPort inputPort)
            : base(validator, inputPort)
        {
        }

        public static IServiceCollection AddDependency(IServiceCollection services)
        {
            services.AddScoped<IRequestValidator<EmptyInputDTO<GetModulesHierarchyOutputDTO>, GetModulesHierarchyOutputDTO>,
                EmptyRequestValidator<EmptyInputDTO<GetModulesHierarchyOutputDTO>, GetModulesHierarchyOutputDTO>>();
            services.AddScoped<IGetModulesHierarchyByUserLoggedInputPort, GetModulesHierarchyByUserLoggedInputPort>();
            services.AddScoped<GetModulesHierarchyByUserLoggedInteractor>();

            return services;
        }
    }
}
