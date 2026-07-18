using DICAPI.Servicios.Api;
using DICAPI.Servicios.Application.Interfaces;
using DICAPI.Servicios.Application.Services;
/*using DICAPI.Servicios.Domain.Interfaces;*/ // <-- Añadido porque el repositorio usa esta capa
using DICAPI.Servicios.Infrastructure.Context;
using DICAPI.Servicios.Infrastructure.Repositories;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.OpenApi.Models;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        //options.JsonSerializerOptions.PropertyNamingPolicy = null;
        // CAMBIO CRÍTICO: Eliminamos 'PropertyNamingPolicy = null' para permitir 
        // que .NET use CamelCase (idAdministrado) en el JSON externo, que es el estándar.
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    });
builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();
// Configuración de Swagger para que lea los comentarios XML generados por tus controladores
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "DICAPI - Módulo de Administrados API",
        Version = "v1",
        Description = "API de Arquitectura Limpia para la gestión y consulta de Administrados."
    });

    // Carga de la documentación XML de los controladores
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});


builder.Services.AddHealthChecks();

builder.ConfigurePersistence();
builder.ConfigureServices();
builder.ConfigureSecurity();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    //app.UseSwaggerUI();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "DICAPI Administrados API v1");
    });
}

app.UseHttpsRedirection();
app.UseCors("DicapiPolicy");
app.UseAuthorization();
app.UseRateLimiter();

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();

namespace DICAPI.Servicios.Api
{
    public static class Bootstrapper
    {
        public static void ConfigurePersistence(this WebApplicationBuilder builder)
        {
            builder.Services.AddSingleton<DapperContext>();
            builder.Services.AddScoped<IAdministradoRepository, AdministradoRepository>();

            // CONFIGURACIÓN CLAVE PARA DAPPER:
            // Crucial para mapear automáticamente 'Nom_Administrado' de SQL Server a 'NomAdministrado' en C#
            Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;
        }

        public static void ConfigureServices(this WebApplicationBuilder builder)
        {
            builder.Services.AddScoped<IAdministradoService, AdministradoService>();
        }

        public static void ConfigureSecurity(this WebApplicationBuilder builder)
        {
            builder.Services.AddRateLimiter(options =>
            {
                options.AddFixedWindowLimiter("strict", limiterOptions =>
                {
                    limiterOptions.PermitLimit = 10;        // <-- Máximo 10 peticiones
                    limiterOptions.Window = TimeSpan.FromSeconds(10); // <-- En una ventana de 10 segundos
                    limiterOptions.QueueLimit = 0;          // <-- No se permite cola de espera
                });
            });

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("DicapiPolicy", policy =>
                    policy.WithOrigins("http://localhost:4200")
                        .AllowAnyMethod()
                        .AllowAnyHeader());
            });
        }
    }
}
