using Apps.Template.Api.Common.Extensions;
using Apps.Template.Api.Extensions;
using Apps.Template.Api.Middlewares;
using Apps.Template.Api.Security.Authentication;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Inyectando las dependencias base del proyecto
builder.Services.AddProjectDependencies(builder.Configuration);

// Agregando la validacion por JWT
builder.Services.AddJwtSecurity(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
    app.MapOpenApi();
    app.MapScalarApiReference();
//}

app.UseHttpsRedirection();

// Configuración de middleware
app.UseMiddleware<ExceptionMiddleware>();

// Configuracion de la authentication
app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
