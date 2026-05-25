using Apps.Template.Api.Business.Contracts;

namespace Apps.Template.Api.Business.UseCases.Security.Modules.SaveModule
{
    public class SaveModuleInteractor : Interactor<SaveModuleInputDTO, SaveModuleOutputDTO>
    {
        public SaveModuleInteractor(IRequestValidator<SaveModuleInputDTO, SaveModuleOutputDTO> validator, 
            ISaveModuleInputPort inputPort) 
            : base(validator, inputPort)
        {

        }
        public static IServiceCollection AddDependency(IServiceCollection services)
        {
            services.AddScoped<IRequestValidator<SaveModuleInputDTO, SaveModuleOutputDTO>, SaveModuleValidator>();
            services.AddScoped<ISaveModuleInputPort, SaveModuleInputPort>();
            services.AddScoped<SaveModuleInteractor>();

            return services;
        }
    }
}
