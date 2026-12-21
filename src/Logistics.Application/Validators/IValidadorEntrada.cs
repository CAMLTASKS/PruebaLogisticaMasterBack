using Logistics.Application.Exceptions;

namespace Logistics.Application.Validators;

/// <summary>
/// Contrato genérico para validadores estrictos de entrada en la capa de aplicación.
/// </summary>
/// <typeparam name="T">Tipo del DTO o comando a validar.</typeparam>
public interface IValidadorEntrada<in T>
{
    /// <summary>
    /// Valida la instancia y retorna el diccionario de errores por campo (vacío si es válida).
    /// </summary>
    IReadOnlyDictionary<string, string[]> Validar(T instancia);

    /// <summary>
    /// Valida la instancia y lanza <see cref="ValidacionEntradaException"/> si existen errores.
    /// </summary>
    void ValidarOArrojar(T instancia)
    {
        IReadOnlyDictionary<string, string[]> errores = Validar(instancia);
        if (errores.Count > 0)
            throw new ValidacionEntradaException(errores);
    }
}
