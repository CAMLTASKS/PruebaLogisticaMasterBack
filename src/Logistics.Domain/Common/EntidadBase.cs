namespace Logistics.Domain.Common;

/// <summary>
/// Clase base para todas las entidades del dominio con identidad única (<see cref="Guid"/>).
/// </summary>
public abstract class EntidadBase
{
    /// <summary>
    /// Identificador único de la entidad.
    /// </summary>
    public Guid Id { get; protected set; }

    /// <summary>
    /// Constructor protegido requerido por herramientas de persistencia o serialización.
    /// </summary>
    protected EntidadBase()
    {
    }

    /// <summary>
    /// Inicializa una entidad garantizando que su identificador no sea vacío.
    /// </summary>
    /// <param name="id">Identificador único de la entidad.</param>
    protected EntidadBase(Guid id)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("El identificador de la entidad no puede estar vacío.", nameof(id));

        Id = id;
    }

    /// <summary>
    /// Determina la igualdad de entidades comparando tipo concreto e identificador.
    /// </summary>
    public override bool Equals(object? obj)
    {
        if (obj is not EntidadBase otra || GetType() != otra.GetType())
            return false;

        if (ReferenceEquals(this, otra))
            return true;

        if (Id == Guid.Empty || otra.Id == Guid.Empty)
            return false;

        return Id == otra.Id;
    }

    /// <summary>
    /// Calcula el código hash basado en el tipo concreto y el <see cref="Id"/>.
    /// </summary>
    public override int GetHashCode() => HashCode.Combine(GetType(), Id);

    /// <summary>Compara igualdad entre dos entidades.</summary>
    public static bool operator ==(EntidadBase? izquierda, EntidadBase? derecha)
        => izquierda is null ? derecha is null : izquierda.Equals(derecha);

    /// <summary>Compara desigualdad entre dos entidades.</summary>
    public static bool operator !=(EntidadBase? izquierda, EntidadBase? derecha)
        => !(izquierda == derecha);
}
