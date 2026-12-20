namespace Logistics.Infrastructure.Security;

/// <summary>
/// Opciones tipadas para emisión y validación de tokens JWT Bearer.
/// La clave secreta debe inyectarse por variables de entorno / User Secrets y tener al menos 32 bytes.
/// </summary>
public sealed class ConfiguracionJwt
{
    /// <summary>Nombre de la sección en configuración (<c>Jwt</c>).</summary>
    public const string Seccion = "Jwt";

    /// <summary>Clave simétrica HMAC-SHA256 (>= 32 bytes).</summary>
    public string ClaveSecreta { get; set; } = string.Empty;

    /// <summary>Emisor del token (<c>iss</c>).</summary>
    public string Emisor { get; set; } = "Logistics.Api";

    /// <summary>Audiencia esperada (<c>aud</c>).</summary>
    public string Audiencia { get; set; } = "Logistics.Web";

    /// <summary>Tiempo de vida del Access Token en minutos (por defecto 30).</summary>
    public int MinutosExpiracion { get; set; } = 30;
}
