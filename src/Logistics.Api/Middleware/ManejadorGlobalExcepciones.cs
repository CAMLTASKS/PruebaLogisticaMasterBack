using System.Diagnostics;
using Logistics.Application.Exceptions;
using Logistics.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Logistics.Api.Middleware;

/// <summary>
/// Manejador global centralizado de excepciones que traduce errores de validación, dominio y sistema
/// al estándar RFC 7807 (<see cref="ProblemDetails"/>) sin filtrar trazas internas al cliente.
/// </summary>
public sealed class ManejadorGlobalExcepciones : IExceptionHandler
{
    private readonly ILogger<ManejadorGlobalExcepciones> _logger;

    /// <summary>
    /// Inicializa el manejador con el logger estructurado de la API.
    /// </summary>
    public ManejadorGlobalExcepciones(ILogger<ManejadorGlobalExcepciones> logger)
    {
        _logger = logger;
    }

    /// <inheritdoc />
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        string traceId = Activity.Current?.Id ?? httpContext.TraceIdentifier;

        if (exception is ValidacionEntradaException validacionEx)
        {
            ValidationProblemDetails validationProblem = new ValidationProblemDetails(
                new Dictionary<string, string[]>(validacionEx.Errores))
            {
                Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1",
                Title = "Error de validación en los datos enviados",
                Status = StatusCodes.Status400BadRequest,
                Detail = validacionEx.Message,
                Instance = httpContext.Request.Path
            };
            validationProblem.Extensions["traceId"] = traceId;

            httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
            await httpContext.Response.WriteAsJsonAsync(validationProblem, cancellationToken);
            return true;
        }

        ProblemDetails problem = ConstruirProblemDetails(httpContext, exception, traceId);

        if (problem.Status == StatusCodes.Status500InternalServerError)
        {
            _logger.LogError(exception, "Error interno no controlado. TraceId={TraceId}", traceId);
        }
        else
        {
            _logger.LogWarning(
                "Excepción controlada ({Status}): {Title}. TraceId={TraceId}",
                problem.Status,
                problem.Title,
                traceId);
        }

        httpContext.Response.StatusCode = problem.Status ?? StatusCodes.Status500InternalServerError;
        await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);
        return true;
    }

    private static ProblemDetails ConstruirProblemDetails(
        HttpContext httpContext,
        Exception exception,
        string traceId)
    {
        ProblemDetails problem = exception switch
        {
            CredencialesInvalidasException credEx => new ProblemDetails
            {
                Type = "https://tools.ietf.org/html/rfc7235#section-3.1",
                Title = "No Autorizado",
                Status = StatusCodes.Status401Unauthorized,
                Detail = credEx.Message,
                Instance = httpContext.Request.Path
            },
            ConflictoIdempotenciaException conflictoEx => new ProblemDetails
            {
                Type = "https://tools.ietf.org/html/rfc7231#section-6.5.8",
                Title = "Conflicto de Idempotencia",
                Status = StatusCodes.Status409Conflict,
                Detail = conflictoEx.Message,
                Instance = httpContext.Request.Path
            },
            RecursoNoEncontradoException notFoundEx => new ProblemDetails
            {
                Type = "https://tools.ietf.org/html/rfc7231#section-6.5.4",
                Title = "Recurso No Encontrado",
                Status = StatusCodes.Status404NotFound,
                Detail = notFoundEx.Message,
                Instance = httpContext.Request.Path
            },
            LimiteVolumenExcedidoException volEx => CrearProblemaNegocio(
                httpContext,
                "https://api.interrapidisimo.com/errors/volume-limit-exceeded",
                "Volumen Excede la Capacidad Operativa",
                volEx.Message,
                new Dictionary<string, object?>
                {
                    ["calculatedVolume"] = volEx.VolumenCalculado,
                    ["maxVolumeAllowed"] = volEx.VolumenMaximoPermitido
                }),
            LimiteValorDeclaradoExcedidoException valEx => CrearProblemaNegocio(
                httpContext,
                "https://api.interrapidisimo.com/errors/declared-value-exceeded",
                "Valor Declarado Excede el Límite Permitido",
                valEx.Message,
                new Dictionary<string, object?>
                {
                    ["currentDeclaredValue"] = valEx.ValorDeclaradoActual,
                    ["maxAllowedDeclaredValue"] = valEx.ValorDeclaradoMaximoPermitido
                }),
            ConfiguracionTarifariaException configEx => new ProblemDetails
            {
                Type = "https://api.interrapidisimo.com/errors/pricing-configuration-invalid",
                Title = "Error en Configuración Tarifaria",
                Status = StatusCodes.Status500InternalServerError,
                Detail = configEx.Message,
                Instance = httpContext.Request.Path
            },
            ReglaDominioException reglaEx => CrearProblemaNegocio(
                httpContext,
                $"https://api.interrapidisimo.com/errors/{reglaEx.CodigoError}",
                "Regla de Negocio Violada",
                reglaEx.Message,
                null),
            _ => new ProblemDetails
            {
                Type = "https://tools.ietf.org/html/rfc7231#section-6.6.1",
                Title = "Error Interno del Servidor",
                Status = StatusCodes.Status500InternalServerError,
                Detail = "Ocurrió un error inesperado procesando la solicitud. Use el traceId para soporte.",
                Instance = httpContext.Request.Path
            }
        };

        problem.Extensions["traceId"] = traceId;
        return problem;
    }

    private static ProblemDetails CrearProblemaNegocio(
        HttpContext httpContext,
        string type,
        string title,
        string detail,
        Dictionary<string, object?>? extensiones)
    {
        ProblemDetails problem = new ProblemDetails
        {
            Type = type,
            Title = title,
            Status = StatusCodes.Status422UnprocessableEntity,
            Detail = detail,
            Instance = httpContext.Request.Path
        };

        if (extensiones is not null)
        {
            foreach (KeyValuePair<string, object?> kvp in extensiones)
                problem.Extensions[kvp.Key] = kvp.Value;
        }

        return problem;
    }
}
