using Logistics.Domain.Exceptions;

namespace Logistics.Domain.Entities;

/// <summary>
/// Parámetro operativo o tarifario parametrizado en base de datos (sin constantes quemadas en código).
/// </summary>
public sealed class ParametroTarifario
{
    /// <summary>Clave única del parámetro (ej. BASE_FARE_COP, IVA_RATE).</summary>
    public string Clave { get; private set; } = string.Empty;

    /// <summary>Valor numérico decimal vigente en base de datos.</summary>
    public decimal ValorDecimal { get; private set; }

    /// <summary>Descripción funcional del parámetro.</summary>
    public string Descripcion { get; private set; } = string.Empty;

    /// <summary>Fecha y hora UTC de la última actualización del parámetro.</summary>
    public DateTime FechaActualizacion { get; private set; }

    private ParametroTarifario()
    {
    }

    /// <summary>
    /// Crea un parámetro tarifario validando su clave identificadora.
    /// </summary>
    public ParametroTarifario(string clave, decimal valorDecimal, string descripcion, DateTime fechaActualizacion)
    {
        if (string.IsNullOrWhiteSpace(clave))
            throw new ConfiguracionTarifariaException("La clave del parámetro tarifario es obligatoria.");

        Clave = clave.Trim();
        ValorDecimal = valorDecimal;
        Descripcion = descripcion?.Trim() ?? string.Empty;
        FechaActualizacion = fechaActualizacion;
    }
}
