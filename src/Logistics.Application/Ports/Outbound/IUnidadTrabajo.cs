namespace Logistics.Application.Ports.Outbound;

/// <summary>
/// Puerto de salida para control transaccional atómico de operaciones de escritura.
/// Garantiza que la reserva del consecutivo de remesa, el envío y la factura ocurran en la misma transacción.
/// </summary>
public interface IUnidadTrabajo
{
    /// <summary>Inicia una transacción en base de datos.</summary>
    Task IniciarTransaccionAsync(CancellationToken ct = default);

    /// <summary>Confirma todos los cambios y cierra la transacción activa.</summary>
    Task ConfirmarTransaccionAsync(CancellationToken ct = default);

    /// <summary>Revierte la transacción activa ante errores de negocio o persistencia.</summary>
    Task RevertirTransaccionAsync(CancellationToken ct = default);

    /// <summary>Persiste los cambios pendientes en el contexto actual.</summary>
    Task<int> GuardarCambiosAsync(CancellationToken ct = default);
}
