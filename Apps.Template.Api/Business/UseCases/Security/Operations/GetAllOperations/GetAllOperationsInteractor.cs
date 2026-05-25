using Apps.Template.Api.Business.Contracts;

namespace Apps.Template.Api.Business.UseCases.Security.Operations.GetAllOperations
{
    public class GetAllOperationsInteractor
        : Interactor<EmptyInputDTO<GetAllOperationsOutputDTO>, GetAllOperationsOutputDTO>
    {
        public GetAllOperationsInteractor(
            IRequestValidator<EmptyInputDTO<GetAllOperationsOutputDTO>, GetAllOperationsOutputDTO> validator,
            IGetAllOperationsInputPort inputPort)
            : base(validator, inputPort)
        {
        }

        public static IServiceCollection AddDependency(IServiceCollection services)
        {
            services.AddScoped<IRequestValidator<EmptyInputDTO<GetAllOperationsOutputDTO>, GetAllOperationsOutputDTO>,
                EmptyRequestValidator<EmptyInputDTO<GetAllOperationsOutputDTO>, GetAllOperationsOutputDTO>>();
            services.AddScoped<IGetAllOperationsInputPort, GetAllOperationsInputPort>();
            services.AddScoped<GetAllOperationsInteractor>();

            return services;
        }
    }
}
