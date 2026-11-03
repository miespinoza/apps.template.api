using Apps.Template.Api.Common.Extensions;
using Apps.Template.Api.Common.Responses;
using Apps.Template.Api.Extensions;
using Apps.Template.Api.Middlewares;
using Scalar.AspNetCore;

const string FrontendCorsPolicy = "Frontend";

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options => options.InvalidModelStateResponseFactory = InvalidModelStateResponse.Create);
builder.Services.AddOpenApi();

// Dependencias del proyecto (persistencia, seguridad, servicios y casos de uso).
builder.Services.AddProjectDependencies(builder.Configuration);

// Autenticación por JWT (la clave se valida al arrancar).
builder.Services.AddJwtSecurity(builder.Configuration);

// Orígenes del front permitidos: Cors:AllowedOrigins en la configuración de cada ambiente.
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options => options.AddPolicy(FrontendCorsPolicy, policy =>
    policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

// La documentación de la API solo se publica en desarrollo.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();
    app.MapScalarApiReference().AllowAnonymous();
}

app.UseHttpsRedirection();

app.UseMiddleware<ExceptionMiddleware>();

app.UseCors(FrontendCorsPolicy);

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

/// <summary>Visible para pruebas de integración (WebApplicationFactory).</summary>
public partial class Program;
