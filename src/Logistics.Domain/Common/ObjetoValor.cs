namespace Logistics.Domain.Common;

/// <summary>
/// Clase base para objetos de valor inmutables cuya igualdad depende de sus atributos y no de un Id.
/// </summary>
public abstract class ObjetoValor : IEquatable<ObjetoValor>
{
    /// <summary>
    /// Retorna los componentes que definen la igualdad estructural del objeto de valor.
    /// </summary>
    protected abstract IEnumerable<object?> ObtenerComponentesIgualdad();

    /// <inheritdoc />
    public override bool Equals(object? obj)
    {
        if (obj is null || obj.GetType() != GetType())
            return false;

        return Equals((ObjetoValor)obj);
    }

    /// <inheritdoc />
    public bool Equals(ObjetoValor? otro)
    {
        if (otro is null || otro.GetType() != GetType())
            return false;

        return ObtenerComponentesIgualdad().SequenceEqual(otro.ObtenerComponentesIgualdad());
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        HashCode hash = new HashCode();
        foreach (object? componente in ObtenerComponentesIgualdad())
            hash.Add(componente);
        return hash.ToHashCode();
    }

    /// <summary>Compara igualdad estructural entre dos objetos de valor.</summary>
    public static bool operator ==(ObjetoValor? izquierda, ObjetoValor? derecha)
        => izquierda is null ? derecha is null : izquierda.Equals(derecha);

    /// <summary>Compara desigualdad estructural entre dos objetos de valor.</summary>
    public static bool operator !=(ObjetoValor? izquierda, ObjetoValor? derecha)
        => !(izquierda == derecha);
}
