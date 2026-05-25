using Apps.Template.Api.Business.Contracts;

namespace Apps.Template.Api.Business.UseCases.Security.Authentication.CreateUser
{
    public class CreateUserInteractor : Interactor<CreateUserInputDTO, CreateUserOutputDTO>
    {
        public CreateUserInteractor(IRequestValidator<CreateUserInputDTO, CreateUserOutputDTO> validator,
            ICreateUserInputPort inputPort) : base(validator, inputPort)
        {
        }

        public static IServiceCollection AddDependency(IServiceCollection services)
        {
            services.AddScoped<IRequestValidator<CreateUserInputDTO, CreateUserOutputDTO>,CreateUserValidator>();

            services.AddScoped<ICreateUserInputPort, CreateUserInputPort>();

            services.AddScoped<CreateUserInteractor>();

            return services;
        }
    }
}
