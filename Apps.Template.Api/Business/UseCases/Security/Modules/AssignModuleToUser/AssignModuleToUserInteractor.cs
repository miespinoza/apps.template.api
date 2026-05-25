using Apps.Template.Api.Business.Contracts;

namespace Apps.Template.Api.Business.UseCases.Security.Modules.AssignModuleToUser
{
    public class AssignModuleToUserInteractor : Interactor<AssignModuleToUserInputDTO, AssignModuleToUserOutputDTO>
    {
        public AssignModuleToUserInteractor(
            IRequestValidator<AssignModuleToUserInputDTO, AssignModuleToUserOutputDTO> validator,
            IAssignModuleToUserInputPort inputPort)
        : base(validator, inputPort)
        {
        }

        public static IServiceCollection AddDependency(IServiceCollection services)
        {
            services.AddScoped<
                IRequestValidator<AssignModuleToUserInputDTO, AssignModuleToUserOutputDTO>,
                AssignModuleToUserValidator>();

            services.AddScoped<
                IAssignModuleToUserInputPort,
                AssignModuleToUserInputPort>();

            services.AddScoped<AssignModuleToUserInteractor>();

            return services;
        }
    }
}
