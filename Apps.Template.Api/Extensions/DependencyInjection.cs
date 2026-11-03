using Apps.Template.Api.Business.Services.Implementations.Logs;
using Apps.Template.Api.Business.Services.Implementations.RRHH.Employee;
using Apps.Template.Api.Business.Services.Implementations.Security;
using Apps.Template.Api.Business.Services.Implementations.Security.Authentication;
using Apps.Template.Api.Business.Services.Interfaces.Logs;
using Apps.Template.Api.Business.Services.Interfaces.RRHH.Employee;
using Apps.Template.Api.Business.Services.Interfaces.Security;
using Apps.Template.Api.Business.Services.Interfaces.Security.Authentication;
using Apps.Template.Api.Business.UseCases;
using Apps.Template.Api.Persistence.Context;
using Apps.Template.Api.Persistence.Interceptors;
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
    /// <summary>
    /// Registro en el contenedor. Aquí van servicios, DbContext, repositorios, seguridad, opciones y
    /// procesos en segundo plano. Los casos de uso van en UseCasesDependencyInjection (una línea cada uno).
    /// </summary>
    public static class DependencyInjection
    {
        public static IServiceCollection AddProjectDependencies(this IServiceCollection services, IConfiguration configuration)
        {
            // Infraestructura
            services.AddSingleton(TimeProvider.System);
            services.AddHttpContextAccessor();

            // Persistencia
            services.AddScoped<AuditableEntityInterceptor>();
            services.AddDbContext<AppDbContext>((serviceProvider, options) =>
            {
                var connectionString = configuration.GetConnectionString("DefaultConnection");

                // Sin cadena (por ejemplo, en "dotnet ef migrations add") se registra igual; falla solo al
                // conectarse. La cadena real va en user-secrets o en ConnectionStrings__DefaultConnection.
                if (string.IsNullOrWhiteSpace(connectionString))
                    options.UseSqlServer(sql => sql.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null));
                else
                    options.UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null));

                options.AddInterceptors(serviceProvider.GetRequiredService<AuditableEntityInterceptor>());
            });

            services.AddScoped(typeof(IReadonlyRepository<>), typeof(ReadonlyRepository<>));
            services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            // Seguridad: sesión, permisos y respuesta 401/403 con BaseResponse
            services.AddScoped<IJwtTokenService, JwtTokenService>();
            services.AddScoped<ICurrentUserService, CurrentUserService>();
            services.AddScoped<IPermissionService, PermissionService>();
            services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();
            services.AddScoped<IAuthorizationHandler, PermissionHandler>();
            services.AddSingleton<IAuthorizationMiddlewareResultHandler, ApiAuthorizationResultHandler>();
            services.AddAuthorization(options =>
            {
                // Todo endpoint exige sesión salvo [AllowAnonymous]: olvidar el atributo no deja nada abierto.
                options.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
            });

            // Services (siempre aquí y por interfaz, nunca dentro de un AddDependency)
            services.AddScoped<IErrorLogService, ErrorLogService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IModuleService, ModuleService>();
            services.AddScoped<IOperationService, OperationService>();
            services.AddScoped<IModuleOperationService, ModuleOperationService>();
            services.AddScoped<IUserPermissionService, UserPermissionService>();
            services.AddScoped<IEmployeeService, EmployeeService>();

            // Casos de uso (Validator + InputPort + Interactor)
            services.AddUseCasesDependencies();

            return services;
        }
    }
}
