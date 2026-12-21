namespace Logistics.Domain.Exceptions;

/// <summary>
/// Se lanza cuando los parámetros o rangos tarifarios cargados desde BD presentan inconsistencias
/// (huecos, solapes o tope desalineado con MAX_DECLARED_VALUE_COP).
/// </summary>
public sealed class ConfiguracionTarifariaException : ReglaDominioException
{
    /// <summary>
    /// Inicializa la excepción indicando la inconsistencia detectada en la configuración tarifaria.
    /// </summary>
    public ConfiguracionTarifariaException(string mensaje)
        : base(mensaje, "configuracion-tarifaria-invalida")
    {
    }
}
