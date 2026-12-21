namespace Logistics.Domain.ValueObjects;

/// <summary>
/// Tipos de documento de identificación permitidos para remitente y destinatario.
/// </summary>
public enum TipoDocumento
{
    /// <summary>Cédula de ciudadanía (numérico, 6 a 10 dígitos).</summary>
    CC = 1,

    /// <summary>Cédula de extranjería (alfanumérico, 6 a 12 caracteres).</summary>
    CE = 2,

    /// <summary>Número de Identificación Tributaria (numérico, 9 a 10 dígitos).</summary>
    NIT = 3,

    /// <summary>Pasaporte (alfanumérico, 5 a 16 caracteres).</summary>
    Pasaporte = 4
}
