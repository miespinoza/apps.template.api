using Apps.Template.Api.Business.Contracts;

namespace Apps.Template.Api.Business.UseCases.Security.Authentication.Login
{
    public class LoginInteractor : Interactor<LoginInputDTO, LoginOutputDTO>
    {
        public LoginInteractor(
            IRequestValidator<LoginInputDTO, LoginOutputDTO> validator,
            ILoginInputPort inputPort) 
            : base(validator, inputPort)
        {

        }

        public static IServiceCollection AddDependency(IServiceCollection services)
        {
            services.AddScoped<IRequestValidator<LoginInputDTO, LoginOutputDTO>,LoginValidator>();
            services.AddScoped<ILoginInputPort,LoginInputPort>();
            services.AddScoped<LoginInteractor>();
            
            return services;
        }
    }
}
