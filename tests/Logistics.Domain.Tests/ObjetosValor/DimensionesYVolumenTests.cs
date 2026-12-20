using Logistics.Domain.Exceptions;
using Logistics.Domain.ValueObjects;

namespace Logistics.Domain.Tests.ObjetosValor;

/// <summary>
/// Pruebas unitarias sobre precisión decimal de volumen e invariantes de peso, dimensiones y dinero.
/// </summary>
public class DimensionesYVolumenTests
{
    [Fact]
    public void Dimensiones_DebeCalcularVolumenDecimalExactoSinErrorBinario()
    {
        Dimensiones dimensiones = Dimensiones.Crear(0.4m, 0.3m, 0.2m);

        Assert.Equal(0.024m, dimensiones.Volumen.MetrosCubicos);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Peso_DebeRechazarCeroONegativo(decimal kilogramos)
    {
        Assert.Throws<ReglaDominioException>(() => Peso.DesdeKilogramos(kilogramos));
    }

    [Theory]
    [InlineData(0, 1, 1)]
    [InlineData(1, 0, 1)]
    [InlineData(1, 1, 0)]
    [InlineData(-0.5, 1, 1)]
    public void Dimensiones_DebeRechazarCeroONegativo(decimal largo, decimal ancho, decimal alto)
    {
        Assert.Throws<ReglaDominioException>(() => Dimensiones.Crear(largo, ancho, alto));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-100)]
    public void DineroPositivo_DebeRechazarCeroONegativo(decimal monto)
    {
        Assert.Throws<ReglaDominioException>(() => Dinero.Positivo(monto));
    }
}
