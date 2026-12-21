namespace Logistics.Application.Ports.Outbound;

/// <summary>
/// Puerto de salida para obtener la hora UTC del sistema de forma determinística y comprobable en pruebas unitarias.
/// </summary>
public interface IRelojSistema
{
    /// <summary>Fecha y hora actual en UTC.</summary>
    DateTime UtcAhora { get; }
}
