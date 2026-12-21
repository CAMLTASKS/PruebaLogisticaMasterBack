namespace Logistics.Domain.Entities;

/// <summary>
/// Registro inmutable de auditoría para trazabilidad de cambios críticos de negocio y seguridad.
/// </summary>
public sealed class RegistroAuditoria
{
    /// <summary>Identificador único del registro de auditoría.</summary>
    public Guid Id { get; private set; }

    /// <summary>Identificador del usuario autenticado (claim NameIdentifier) o SYSTEM.</summary>
    public string UsuarioId { get; private set; } = string.Empty;

    /// <summary>Nombre visible o login del usuario que ejecutó la acción.</summary>
    public string NombreUsuario { get; private set; } = string.Empty;

    /// <summary>Nombre lógico de la entidad auditada.</summary>
    public string Entidad { get; private set; } = string.Empty;

    /// <summary>Identificador o clave natural de la entidad afectada.</summary>
    public string IdentificadorEntidad { get; private set; } = string.Empty;

    /// <summary>Acción ejecutada (ej. ACTUALIZACION_TARIFA, ACTUALIZACION_SEGUIMIENTO).</summary>
    public string Accion { get; private set; } = string.Empty;

    /// <summary>Representación del estado previo al cambio.</summary>
    public string? ValorAnterior { get; private set; }

    /// <summary>Representación del estado posterior al cambio.</summary>
    public string ValorNuevo { get; private set; } = string.Empty;

    /// <summary>Marca de tiempo UTC exacta en que ocurrió la operación.</summary>
    public DateTime FechaUtc { get; private set; }

    /// <summary>Constructor protegido requerido por EF Core.</summary>
    private RegistroAuditoria()
    {
    }

    /// <summary>
    /// Crea un registro de auditoría inmutable listo para persistirse.
    /// </summary>
    public static RegistroAuditoria Crear(
        string usuarioId,
        string nombreUsuario,
        string entidad,
        string identificadorEntidad,
        string accion,
        string? valorAnterior,
        string valorNuevo,
        DateTime fechaUtc)
    {
        return new RegistroAuditoria
        {
            Id = Guid.NewGuid(),
            UsuarioId = string.IsNullOrWhiteSpace(usuarioId) ? "system" : usuarioId.Trim(),
            NombreUsuario = string.IsNullOrWhiteSpace(nombreUsuario) ? "Sistema" : nombreUsuario.Trim(),
            Entidad = entidad.Trim(),
            IdentificadorEntidad = identificadorEntidad.Trim(),
            Accion = accion.Trim(),
            ValorAnterior = valorAnterior,
            ValorNuevo = valorNuevo,
            FechaUtc = fechaUtc
        };
    }
}
