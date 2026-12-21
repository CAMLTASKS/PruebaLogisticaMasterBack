using System.Text;
using Logistics.Infrastructure.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace Logistics.Api.Extensions;

/// <summary>
/// Extensiones de configuración para autenticación JWT Bearer y política de autorización por defecto.
/// </summary>
public static class ExtensionesAutenticacion
{
    /// <summary>
    /// Configura validación estricta de tokens JWT (<c>ClockSkew = Zero</c>), respuestas 401/403 RFC 7807
    /// y política por defecto que exige autenticación en todos los endpoints salvo <c>[AllowAnonymous]</c>.
    /// </summary>
    public static IServiceCollection AgregarAutenticacionJwt(
        this IServiceCollection servicios,
        IConfiguration configuracion)
    {
        ConfiguracionJwt jwtConfig = configuracion.GetSection(ConfiguracionJwt.Seccion).Get<ConfiguracionJwt>()
            ?? throw new InvalidOperationException("No se encontró la sección de configuración 'Jwt'.");

        byte[] claveBytes = Encoding.UTF8.GetBytes(jwtConfig.ClaveSecreta);
        if (claveBytes.Length < 32)
            throw new InvalidOperationException("Jwt:ClaveSecreta debe tener al menos 32 bytes (256 bits).");

        servicios.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(opciones =>
            {
                opciones.MapInboundClaims = false;
                opciones.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwtConfig.Emisor,
                    ValidateAudience = true,
                    ValidAudience = jwtConfig.Audiencia,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(claveBytes)
                };

                opciones.Events = new JwtBearerEvents
                {
                    OnMessageReceived = contexto =>
                    {
                        string? accessToken = contexto.Request.Query["access_token"];
                        PathString ruta = contexto.HttpContext.Request.Path;
                        if (!string.IsNullOrWhiteSpace(accessToken) && ruta.StartsWithSegments("/hubs/tracking"))
                        {
                            contexto.Token = accessToken;
                        }
                        return Task.CompletedTask;
                    },
                    OnChallenge = async contexto =>
                    {
                        contexto.HandleResponse();
                        contexto.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        ProblemDetails problem = new ProblemDetails
                        {
                            Type = "https://tools.ietf.org/html/rfc7235#section-3.1",
                            Title = "No Autorizado",
                            Status = StatusCodes.Status401Unauthorized,
                            Detail = "Acceso denegado. Se requiere un token Bearer JWT válido para acceder a este recurso.",
                            Instance = contexto.Request.Path
                        };
                        await contexto.Response.WriteAsJsonAsync(problem);
                    },
                    OnForbidden = async contexto =>
                    {
                        contexto.Response.StatusCode = StatusCodes.Status403Forbidden;
                        ProblemDetails problem = new ProblemDetails
                        {
                            Type = "https://tools.ietf.org/html/rfc7231#section-6.5.3",
                            Title = "Acceso Prohibido",
                            Status = StatusCodes.Status403Forbidden,
                            Detail = "No tiene permisos suficientes para ejecutar esta operación.",
                            Instance = contexto.Request.Path
                        };
                        await contexto.Response.WriteAsJsonAsync(problem);
                    }
                };
            });

        servicios.AddAuthorizationBuilder()
            .SetFallbackPolicy(new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build());

        return servicios;
    }
}
