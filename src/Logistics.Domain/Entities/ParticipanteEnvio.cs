using Logistics.Domain.Common;
using Logistics.Domain.Exceptions;
using Logistics.Domain.ValueObjects;

namespace Logistics.Domain.Entities;

/// <summary>
/// Objeto de valor compuesto que agrupa los datos validados de un participante del envío (remitente o destinatario).
/// </summary>
public sealed class ParticipanteEnvio : ObjetoValor
{
    /// <summary>Tipo y número de documento validado.</summary>
    public NumeroDocumento Documento { get; } = null!;

    /// <summary>Nombres y apellidos estructurados en 4 casillas.</summary>
    public NombrePersona Nombre { get; } = null!;

    /// <summary>Código DANE de la ciudad de origen o destino.</summary>
    public string CodigoCiudad { get; } = string.Empty;

    /// <summary>Dirección física validada.</summary>
    public Direccion Direccion { get; } = null!;

    /// <summary>Teléfono numérico de contacto.</summary>
    public Telefono Telefono { get; } = null!;

    private ParticipanteEnvio()
    {
    }

    private ParticipanteEnvio(
        NumeroDocumento documento,
        NombrePersona nombre,
        string codigoCiudad,
        Direccion direccion,
        Telefono telefono)
    {
        Documento = documento;
        Nombre = nombre;
        CodigoCiudad = codigoCiudad;
        Direccion = direccion;
        Telefono = telefono;
    }

    /// <summary>
    /// Crea un participante del envío garantizando que todos sus datos obligatorios sean válidos.
    /// </summary>
    public static ParticipanteEnvio Crear(
        NumeroDocumento documento,
        NombrePersona nombre,
        string codigoCiudad,
        Direccion direccion,
        Telefono telefono)
    {
        ArgumentNullException.ThrowIfNull(documento);
        ArgumentNullException.ThrowIfNull(nombre);
        ArgumentNullException.ThrowIfNull(direccion);
        ArgumentNullException.ThrowIfNull(telefono);

        if (string.IsNullOrWhiteSpace(codigoCiudad))
            throw new ReglaDominioException("La ciudad es obligatoria.", "ciudad-invalida");

        return new ParticipanteEnvio(documento, nombre, codigoCiudad.Trim(), direccion, telefono);
    }

    /// <summary>
    /// Retorna una nueva instancia del participante actualizando únicamente su dirección física validada.
    /// </summary>
    public ParticipanteEnvio ActualizarDireccion(Direccion nuevaDireccion)
    {
        ArgumentNullException.ThrowIfNull(nuevaDireccion);
        return new ParticipanteEnvio(Documento, Nombre, CodigoCiudad, nuevaDireccion, Telefono);
    }

    /// <inheritdoc />
    protected override IEnumerable<object?> ObtenerComponentesIgualdad()
    {
        yield return Documento;
        yield return Nombre;
        yield return CodigoCiudad;
        yield return Direccion;
        yield return Telefono;
    }
}
