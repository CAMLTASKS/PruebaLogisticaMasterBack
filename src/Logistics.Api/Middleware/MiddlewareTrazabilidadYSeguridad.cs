namespace Logistics.Api.Middleware;

/// <summary>
/// Middleware que propaga un identificador único de correlación (<c>X-Correlation-Id</c>)
/// e inyecta cabeceras HTTP de endurecimiento de seguridad en todas las respuestas.
/// </summary>
public sealed class MiddlewareTrazabilidadYSeguridad
{
    private const string CabeceraCorrelacion = "X-Correlation-Id";
    private readonly RequestDelegate _siguiente;

    /// <summary>
    /// Inicializa el middleware con el siguiente delegado del pipeline.
    /// </summary>
    public MiddlewareTrazabilidadYSeguridad(RequestDelegate siguiente)
    {
        _siguiente = siguiente;
    }

    /// <summary>
    /// Procesa la petición propagando el identificador de correlación y aplicando cabeceras de seguridad.
    /// </summary>
    public async Task InvokeAsync(HttpContext contexto)
    {
        string correlationId = contexto.Request.Headers.TryGetValue(CabeceraCorrelacion, out Microsoft.Extensions.Primitives.StringValues valor)
            && !string.IsNullOrWhiteSpace(valor)
            ? valor.ToString()
            : Guid.NewGuid().ToString("N");

        contexto.TraceIdentifier = correlationId;

        contexto.Response.OnStarting(() =>
        {
            contexto.Response.Headers[CabeceraCorrelacion] = correlationId;
            contexto.Response.Headers["X-Content-Type-Options"] = "nosniff";
            contexto.Response.Headers["X-Frame-Options"] = "DENY";
            contexto.Response.Headers["Referrer-Policy"] = "no-referrer";
            return Task.CompletedTask;
        });

        await _siguiente(contexto);
    }
}
