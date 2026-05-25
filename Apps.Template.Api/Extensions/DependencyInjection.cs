using Apps.Template.Api.Business.Mappers.Implementations;
using Apps.Template.Api.Business.Mappers.Interfaces;
using Apps.Template.Api.Business.Services.Implementations.Logs;
using Apps.Template.Api.Business.Services.Implementations.Security;
using Apps.Template.Api.Business.Services.Implementations.Security.Authentication;
using Apps.Template.Api.Business.Services.Interfaces.Logs;
using Apps.Template.Api.Business.Services.Interfaces.Security;
using Apps.Template.Api.Business.Services.Interfaces.Security.Authentication;
using Apps.Template.Api.Business.UseCases;
using Apps.Template.Api.Persistence.Context;
using Apps.Template.Api.Repositories.Implementations;
using Apps.Template.Api.Repositories.Interfaces;
using Apps.Template.Api.Security.Authentication;
using Apps.Template.Api.Security.Authorization;
using Apps.Template.Api.Security.CurrentUser;
using Apps.Template.Api.Security.Permissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace Apps.Template.Api.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddProjectDependencies(
        this IServiceCollection services,
        IConfiguration configuration)
        {
            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection"),
                    sqlOptions =>
                    {
                        sqlOptions.EnableRetryOnFailure(
                            maxRetryCount: 5,
                            maxRetryDelay: TimeSpan.FromSeconds(10),
                            errorNumbersToAdd: null);
                    });
            });
            
            services.AddHttpContextAccessor();
            // JWT
            services.Configure<JwtSettings>(configuration.GetSection(nameof(JwtSettings)));
            services.AddScoped<IJwtTokenService, JwtTokenService>();

            services.AddScoped(typeof(IReadonlyRepository<>), typeof(ReadonlyRepository<>));
            services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            services.AddScoped<IMapperService, MapperService>();
            services.AddScoped<IErrorLogService, ErrorLogService>();
            // Permissions
            services.AddScoped<IPermissionService, PermissionService>();
            services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();
            services.AddScoped<IAuthorizationHandler, PermissionHandler>();
            services.AddAuthorization();

            // manejador de servicios (se deben poner aqui todos los servicios)
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IJwtTokenService, JwtTokenService>();
            services.AddScoped<ICurrentUserService, CurrentUserService>();
            services.AddScoped<IModuleService, ModuleService>();
            services.AddScoped<IOperationService, OperationService>();
            services.AddScoped<IModuleOperationService, ModuleOperationService>();
            services.AddScoped<IUserPermissionService, UserPermissionService>();
            services.AddScoped<IUserService, UserService>();

            // se inyectan los interactor
            services.AddUseCasesDependencies();

            return services;
        }
    }
}
