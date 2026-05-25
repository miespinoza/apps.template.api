using Apps.Template.Api.Business.Contracts;
using Apps.Template.Api.Business.UseCases.Security.Modules.GetAllModules;

namespace Apps.Template.Api.Business.UseCases.Security.Modules.GetModuleByCode
{
    public class GetModuleByCodeInteractor : Interactor<ByCodeInputDTO<GetModuleOutputDTO>, GetModuleOutputDTO>
    {
        public GetModuleByCodeInteractor( IRequestValidator<
            ByCodeInputDTO<GetModuleOutputDTO>,
            GetModuleOutputDTO> validator,
            IGetModuleByCodeInputPort inputPort)
        : base(validator, inputPort)
        {
        }

        public static IServiceCollection AddDependency(IServiceCollection services)
        {
            services.AddScoped<IRequestValidator<ByCodeInputDTO<GetModuleOutputDTO>,GetModuleOutputDTO>,
                ByCodeValidator<ByCodeInputDTO<GetModuleOutputDTO>,GetModuleOutputDTO>>();
            services.AddScoped<IGetModuleByCodeInputPort, GetModuleByCodeInputPort>();
            services.AddScoped<GetModuleByCodeInteractor>();

            return services;
        }
    }
}
