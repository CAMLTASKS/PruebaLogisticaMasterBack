using System.Threading.RateLimiting;
using Logistics.Api.Middleware;
using Logistics.Api.Services;
using Logistics.Application.Ports.Outbound;
using Microsoft.AspNetCore.RateLimiting;

namespace Logistics.Api.Extensions;

/// <summary>
/// Registro modular de servicios propios de la capa de entrada API (CORS, Rate Limiting, HealthChecks y RFC 7807).
/// </summary>
public static class ExtensionesApi
{
    /// <summary>Nombre de la política CORS restringida al origen del cliente frontend.</summary>
    public const string PoliticaCorsFrontend = "FrontendCorsPolicy";

    /// <summary>Nombre de la política de limitación de peticiones para el endpoint de login.</summary>
    public const string PoliticaRateLimitLogin = "login";

    /// <summary>
    /// Configura controladores, ProblemDetails, manejo global de excepciones, CORS, Rate Limiting y HealthChecks.
    /// </summary>
    public static IServiceCollection AgregarCapaApi(
        this IServiceCollection servicios,
        IConfiguration configuracion)
    {
        servicios.AddControllers();
        servicios.AddHttpContextAccessor();
        servicios.AddSignalR();
        servicios.AddScoped<IUsuarioActual, UsuarioActualHttp>();
        servicios.AddSingleton<INotificadorTracking, NotificadorTrackingSignalR>();
        servicios.AddProblemDetails();
        servicios.AddExceptionHandler<ManejadorGlobalExcepciones>();

        string[] origenesPermitidos = configuracion.GetSection("Cors:AllowedOrigins").Get<string[]>()
            ?? ["http://localhost:4200"];

        servicios.AddCors(opciones =>
        {
            opciones.AddPolicy(PoliticaCorsFrontend, builder =>
            {
                builder.WithOrigins(origenesPermitidos)
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials();
            });
        });

        int limiteLoginPorMinuto = configuracion.GetValue<int?>("Security:LoginRateLimitPerMinute") ?? 10;

        servicios.AddRateLimiter(opciones =>
        {
            opciones.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            opciones.AddFixedWindowLimiter(PoliticaRateLimitLogin, limiter =>
            {
                limiter.PermitLimit = limiteLoginPorMinuto;
                limiter.Window = TimeSpan.FromMinutes(1);
                limiter.QueueLimit = 0;
            });
        });

        servicios.AddHealthChecks()
            .AddCheck<VerificacionSaludMySql>("mysql");

        servicios.AgregarAutenticacionJwt(configuracion);
        servicios.AgregarSwaggerConJwt();

        return servicios;
    }
}
