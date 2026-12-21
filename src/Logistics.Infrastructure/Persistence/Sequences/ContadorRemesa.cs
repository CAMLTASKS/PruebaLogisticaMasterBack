namespace Logistics.Infrastructure.Persistence.Sequences;

/// <summary>
/// Entidad de persistencia para el contador transaccional único de consecutivo de remesa.
/// Evita huecos y colisiones bajo concurrencia mediante token de concurrencia optimista.
/// </summary>
public sealed class ContadorRemesa
{
    /// <summary>Identificador fijo de la fila contadora (1).</summary>
    public byte Id { get; set; }

    /// <summary>Último número de remesa asignado (sembrado en 1000000 para iniciar en 1000001).</summary>
    public long UltimoValor { get; set; }
}
