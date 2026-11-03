using Apps.Template.Api.Security.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace Apps.Template.Api.Common.Extensions
{
    public static class JwtExtensions
    {
        public static IServiceCollection AddJwtSecurity(this IServiceCollection services, IConfiguration configuration)
        {
            // Falla al arrancar (no en el primer request) si falta la configuración o la clave es débil.
            services.AddOptions<JwtSettings>()
                .Bind(configuration.GetSection(nameof(JwtSettings)))
                .ValidateDataAnnotations()
                .Validate(
                    s => Encoding.UTF8.GetByteCount(s.SecretKey) >= JwtSettings.MinSecretKeyBytes,
                    $"JwtSettings:SecretKey debe tener al menos {JwtSettings.MinSecretKeyBytes} bytes. Configúrala con dotnet user-secrets o con la variable de entorno JwtSettings__SecretKey.")
                .ValidateOnStart();

            services
                .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer();

            // Los parámetros se leen de las opciones ya validadas, no al registrar: así dotnet ef y
            // las pruebas pueden construir el host sin la clave.
            services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
                .Configure<IOptions<JwtSettings>>((options, jwtOptions) =>
                {
                    var settings = jwtOptions.Value;

                    options.MapInboundClaims = false;
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = settings.Issuer,
                        ValidateAudience = true,
                        ValidAudience = settings.Audience,
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.SecretKey)),
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.Zero,
                        NameClaimType = JwtClaims.Username
                    };
                });

            return services;
        }
    }
}
