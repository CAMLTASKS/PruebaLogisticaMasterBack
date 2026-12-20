using Logistics.Application.DTOs;
using Logistics.Domain.ValueObjects;

namespace Logistics.Application.Validators;

/// <summary>
/// Validador estricto de entrada para <see cref="CrearEnvioSolicitudDto"/>.
/// Reutiliza las reglas canónicas de los objetos de valor del dominio sin duplicar expresiones regulares.
/// </summary>
public sealed class ValidadorCrearEnvio : IValidadorEntrada<CrearEnvioSolicitudDto>
{
    /// <inheritdoc />
    public IReadOnlyDictionary<string, string[]> Validar(CrearEnvioSolicitudDto instancia)
    {
        Dictionary<string, List<string>> errores = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);

        if (instancia is null)
        {
            AgregarError(errores, "solicitud", "El cuerpo de la solicitud es obligatorio.");
            return Convertir(errores);
        }

        ValidarParticipante(errores, "remitente", instancia.Remitente);
        ValidarParticipante(errores, "destinatario", instancia.Destinatario);

        if (instancia.LargoM <= 0m)
            AgregarError(errores, "largoM", "El largo debe ser mayor a 0 metros.");
        if (instancia.AnchoM <= 0m)
            AgregarError(errores, "anchoM", "El ancho debe ser mayor a 0 metros.");
        if (instancia.AltoM <= 0m)
            AgregarError(errores, "altoM", "El alto debe ser mayor a 0 metros.");
        if (instancia.PesoKg <= 0m)
            AgregarError(errores, "pesoKg", "El peso debe ser mayor a 0 kg.");
        if (instancia.ValorDeclaradoCop <= 0m)
            AgregarError(errores, "valorDeclaradoCop", "El valor declarado debe ser mayor a 0 COP.");

        return Convertir(errores);
    }

    private static void ValidarParticipante(
        Dictionary<string, List<string>> errores,
        string prefijo,
        CrearParticipanteDto? participante)
    {
        if (participante is null)
        {
            AgregarError(errores, prefijo, $"Los datos del {prefijo} son obligatorios.");
            return;
        }

        if (!Enum.TryParse<TipoDocumento>(participante.TipoDocumento?.Trim(), ignoreCase: true, out TipoDocumento tipoDoc)
            || !Enum.IsDefined(tipoDoc))
        {
            AgregarError(errores, $"{prefijo}.tipoDocumento", "El tipo de documento debe ser CC, CE, NIT o Pasaporte.");
        }
        else if (!NumeroDocumento.TryCrear(tipoDoc, participante.NumeroDocumento, out _, out string errorDoc))
        {
            AgregarError(errores, $"{prefijo}.numeroDocumento", errorDoc);
        }

        ValidarNombre(errores, $"{prefijo}.primerNombre", participante.PrimerNombre, "El primer nombre", esObligatorio: true);
        ValidarNombre(errores, $"{prefijo}.segundoNombre", participante.SegundoNombre, "El segundo nombre", esObligatorio: false);
        ValidarNombre(errores, $"{prefijo}.primerApellido", participante.PrimerApellido, "El primer apellido", esObligatorio: true);
        ValidarNombre(errores, $"{prefijo}.segundoApellido", participante.SegundoApellido, "El segundo apellido", esObligatorio: false);

        if (string.IsNullOrWhiteSpace(participante.CodigoCiudad) || participante.CodigoCiudad.Trim().Length > 10)
            AgregarError(errores, $"{prefijo}.codigoCiudad", "El código DANE de la ciudad es obligatorio.");

        if (!Direccion.TryCrear(participante.Direccion, out _, out string errorDireccion))
            AgregarError(errores, $"{prefijo}.direccion", errorDireccion);

        if (!Telefono.TryCrear(participante.Telefono, out _, out string errorTelefono))
            AgregarError(errores, $"{prefijo}.telefono", errorTelefono);
    }

    private static void ValidarNombre(
        Dictionary<string, List<string>> errores,
        string campo,
        string? valor,
        string etiqueta,
        bool esObligatorio)
    {
        if (!NombrePersona.TryValidarParte(valor, etiqueta, esObligatorio, out _, out string mensajeError))
            AgregarError(errores, campo, mensajeError);
    }

    private static void AgregarError(Dictionary<string, List<string>> errores, string campo, string mensaje)
    {
        if (!errores.TryGetValue(campo, out List<string>? lista))
        {
            lista = [];
            errores[campo] = lista;
        }

        lista.Add(mensaje);
    }

    private static IReadOnlyDictionary<string, string[]> Convertir(Dictionary<string, List<string>> errores)
        => errores.ToDictionary(kvp => kvp.Key, kvp => kvp.Value.ToArray(), StringComparer.OrdinalIgnoreCase);
}
