using Logistics.Application.DTOs;
using Logistics.Application.Exceptions;
using Logistics.Application.Validators;

namespace Logistics.Application.Tests.Validadores;

/// <summary>
/// Pruebas unitarias independientes del validador genérico de paginación.
/// </summary>
public class ValidadorPaginacionTests
{
    private readonly ValidadorPaginacion _validador = new();

    [Theory]
    [InlineData(1, 1)]
    [InlineData(1, 20)]
    [InlineData(5, 100)]
    public void Validar_DebeAceptarValoresDentroDeRango(int pagina, int tamanoPagina)
    {
        IReadOnlyDictionary<string, string[]> errores = _validador.Validar(new ParametrosPaginacionDto(pagina, tamanoPagina));

        Assert.Empty(errores);
    }

    [Theory]
    [InlineData(0, 20, "pagina")]
    [InlineData(-1, 20, "pagina")]
    [InlineData(1, 0, "tamanoPagina")]
    [InlineData(1, 101, "tamanoPagina")]
    public void ValidarOArrojar_DebeLanzarValidacionEntradaException_CuandoSuperaLimites(
        int pagina,
        int tamanoPagina,
        string campoEsperado)
    {
        ValidacionEntradaException ex = Assert.Throws<ValidacionEntradaException>(() =>
            ((IValidadorEntrada<ParametrosPaginacionDto>)_validador)
                .ValidarOArrojar(new ParametrosPaginacionDto(pagina, tamanoPagina)));

        Assert.True(ex.Errores.ContainsKey(campoEsperado));
    }
}
