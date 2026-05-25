using Apps.Template.Api.Business.Contracts;

namespace Apps.Template.Api.Business.UseCases.Security.Modules.GetAllModules
{
    public class GetAllModulesInteractor
        : Interactor<EmptyInputDTO<GetAllModulesOutputDTO>, GetAllModulesOutputDTO>
    {
        public GetAllModulesInteractor(
            IRequestValidator<EmptyInputDTO<GetAllModulesOutputDTO>, GetAllModulesOutputDTO> validator,
            IGetAllModulesInputPort inputPort)
        : base(validator, inputPort)
        {
        }

        public static IServiceCollection AddDependency(IServiceCollection services)
        {
            services.AddScoped<IRequestValidator<EmptyInputDTO<GetAllModulesOutputDTO>, GetAllModulesOutputDTO>,
                EmptyRequestValidator<EmptyInputDTO<GetAllModulesOutputDTO>, GetAllModulesOutputDTO>>();
            services.AddScoped<IGetAllModulesInputPort, GetAllModulesInputPort>();
            services.AddScoped<GetAllModulesInteractor>();

            return services;
        }
    }
}
