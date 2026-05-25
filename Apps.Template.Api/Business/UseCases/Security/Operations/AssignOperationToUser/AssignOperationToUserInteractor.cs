using Apps.Template.Api.Business.Contracts;

namespace Apps.Template.Api.Business.UseCases.Security.Operations.AssignOperationToUser
{
    public class AssignOperationToUserInteractor : Interactor<AssignOperationToUserInputDTO, AssignOperationToUserOutputDTO>
    {
        public AssignOperationToUserInteractor(
            IRequestValidator<AssignOperationToUserInputDTO, AssignOperationToUserOutputDTO> validator,
            IAssignOperationToUserInputPort inputPort)
            : base(validator, inputPort)
        {
        }

        public static IServiceCollection AddDependency(IServiceCollection services)
        {
            services.AddScoped<
                IRequestValidator<AssignOperationToUserInputDTO, AssignOperationToUserOutputDTO>,
                AssignOperationToUserValidator>();

            services.AddScoped<
                IAssignOperationToUserInputPort,
                AssignOperationToUserInputPort>();

            services.AddScoped<AssignOperationToUserInteractor>();

            return services;
        }
    }
}
