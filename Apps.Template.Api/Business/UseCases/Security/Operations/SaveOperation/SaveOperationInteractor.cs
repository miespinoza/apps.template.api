using Apps.Template.Api.Business.Contracts;

namespace Apps.Template.Api.Business.UseCases.Security.Operations.SaveOperation
{
    public class SaveOperationInteractor : Interactor<SaveOperationInputDTO, SaveOperationOutputDTO>
    {
        public SaveOperationInteractor(IRequestValidator<SaveOperationInputDTO, SaveOperationOutputDTO> validator, 
            ISaveOperationInputPort inputPort) : base(validator, inputPort)
        {
        }

        public static IServiceCollection AddDependency(IServiceCollection services)
        {
            services.AddScoped<IRequestValidator<SaveOperationInputDTO, SaveOperationOutputDTO>, SaveOperationValidator>();
            services.AddScoped<ISaveOperationInputPort, SaveOperationInputPort>();
            services.AddScoped<SaveOperationInteractor>();

            return services;
        }
    }
}
