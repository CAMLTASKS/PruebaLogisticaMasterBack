using Logistics.Domain.Entities;
using Logistics.Domain.Exceptions;
using Logistics.Domain.Services;
using Logistics.Domain.ValueObjects;

namespace Logistics.Domain.Tests.Servicios;

/// <summary>
/// Pruebas unitarias de liquidación tarifaria, fronteras de rangos, parámetros dinámicos y límites operativos.
/// </summary>
public class CalculadoraTarifasTests
{
    private static ReglasTarifarias CrearReglasPorDefecto(
        decimal pesoBaseKg = 5m,
        decimal tarifaBaseCop = 45_000m,
        decimal tarifaKgAdicionalCop = 2_000m,
        decimal valorDeclaradoMaximoCop = 1_500_000m,
        decimal volumenMaximoM3 = 1.2m,
        decimal tasaIva = 0.19m)
    {
        RangoValorDeclarado[] rangos =
        [
            new RangoValorDeclarado(0m, 100_000m, 0.010m, true, 1),
            new RangoValorDeclarado(100_000m, 500_000m, 0.015m, true, 2),
            new RangoValorDeclarado(500_000m, 750_000m, 0.025m, true, 3),
            new RangoValorDeclarado(750_000m, 1_000_000m, 0.030m, true, 4),
            new RangoValorDeclarado(1_000_000m, 1_500_000m, 0.040m, true, 5)
        ];

        return new ReglasTarifarias(
            pesoBaseKg,
            tarifaBaseCop,
            tarifaKgAdicionalCop,
            valorDeclaradoMaximoCop,
            volumenMaximoM3,
            tasaIva,
            rangos);
    }

    [Theory]
    [InlineData(4, 0.4, 0.3, 0.2, 80_000, 0.024, 45_000, 0.010, 450, 45_450, 8_635.50, 54_085.50)]
    [InlineData(8, 0.5, 0.5, 0.4, 600_000, 0.100, 51_000, 0.025, 1_275, 52_275, 9_932.25, 62_207.25)]
    [InlineData(15, 1.0, 1.0, 1.0, 1_200_000, 1.000, 65_000, 0.040, 2_600, 67_600, 12_844.00, 80_444.00)]
    public void Calcular_DebeCoincidirExactamenteConEscenariosOficiales(
        decimal pesoKg,
        decimal largoM,
        decimal anchoM,
        decimal altoM,
        decimal valorDeclaradoCop,
        decimal volumenEsperadoM3,
        decimal valorBrutoEsperado,
        decimal tasaRecargoEsperada,
        decimal cargoEsperado,
        decimal subtotalEsperado,
        decimal ivaEsperado,
        decimal totalEsperado)
    {
        ReglasTarifarias reglas = CrearReglasPorDefecto();

        ResultadoLiquidacion resultado = CalculadoraTarifasEnvio.Calcular(
            Peso.DesdeKilogramos(pesoKg),
            Dimensiones.Crear(largoM, anchoM, altoM),
            Dinero.Positivo(valorDeclaradoCop),
            reglas);

        Assert.Equal(volumenEsperadoM3, resultado.Volumen.MetrosCubicos);
        Assert.Equal(valorBrutoEsperado, resultado.ValorBruto);
        Assert.Equal(tasaRecargoEsperada, resultado.TasaRecargo);
        Assert.Equal(cargoEsperado, resultado.CargoValorDeclarado);
        Assert.Equal(subtotalEsperado, resultado.Subtotal);
        Assert.Equal(ivaEsperado, resultado.ValorIva);
        Assert.Equal(totalEsperado, resultado.Total);
    }

    [Theory]
    [InlineData(100_000, 0.010)]
    [InlineData(100_001, 0.015)]
    [InlineData(500_000, 0.015)]
    [InlineData(500_001, 0.025)]
    [InlineData(750_000, 0.025)]
    [InlineData(750_001, 0.030)]
    [InlineData(1_000_000, 0.030)]
    [InlineData(1_000_001, 0.040)]
    [InlineData(1_500_000, 0.040)]
    public void Calcular_DebeAplicarFronterasExactasDeValorDeclarado(decimal valorDeclaradoCop, decimal tasaEsperada)
    {
        ReglasTarifarias reglas = CrearReglasPorDefecto();

        ResultadoLiquidacion resultado = CalculadoraTarifasEnvio.Calcular(
            Peso.DesdeKilogramos(5m),
            Dimensiones.Crear(0.5m, 0.5m, 0.4m),
            Dinero.Positivo(valorDeclaradoCop),
            reglas);

        Assert.Equal(tasaEsperada, resultado.TasaRecargo);
    }

    [Theory]
    [InlineData(5.00, 45_000)]
    [InlineData(5.01, 47_000)]
    [InlineData(6.00, 47_000)]
    [InlineData(6.01, 49_000)]
    public void Calcular_DebeCobrarKilosAdicionalesConCeiling(decimal pesoKg, decimal valorBrutoEsperado)
    {
        ReglasTarifarias reglas = CrearReglasPorDefecto();

        ResultadoLiquidacion resultado = CalculadoraTarifasEnvio.Calcular(
            Peso.DesdeKilogramos(pesoKg),
            Dimensiones.Crear(0.4m, 0.3m, 0.2m),
            Dinero.Positivo(80_000m),
            reglas);

        Assert.Equal(valorBrutoEsperado, resultado.ValorBruto);
    }

    [Fact]
    public void Calcular_DebePermitirLimiteVolumetricoExacto()
    {
        ReglasTarifarias reglas = CrearReglasPorDefecto();

        ResultadoLiquidacion resultado = CalculadoraTarifasEnvio.Calcular(
            Peso.DesdeKilogramos(4m),
            Dimensiones.Crear(1.2m, 1.0m, 1.0m),
            Dinero.Positivo(80_000m),
            reglas);

        Assert.Equal(1.2m, resultado.Volumen.MetrosCubicos);
    }

    [Theory]
    [InlineData(1.5, 1.0, 0.9)]
    [InlineData(1.21, 1.0, 1.0)]
    public void Calcular_DebeLanzarLimiteVolumenExcedido_CuandoSuperaMaximo(
        decimal largoM,
        decimal anchoM,
        decimal altoM)
    {
        ReglasTarifarias reglas = CrearReglasPorDefecto();

        LimiteVolumenExcedidoException ex = Assert.Throws<LimiteVolumenExcedidoException>(() =>
            CalculadoraTarifasEnvio.Calcular(
                Peso.DesdeKilogramos(4m),
                Dimensiones.Crear(largoM, anchoM, altoM),
                Dinero.Positivo(80_000m),
                reglas));

        Assert.Equal(1.2m, ex.VolumenMaximoPermitido);
        Assert.True(ex.VolumenCalculado > 1.2m);
    }

    [Fact]
    public void Calcular_DebeLanzarLimiteValorDeclaradoExcedido_CuandoSuperaTope()
    {
        ReglasTarifarias reglas = CrearReglasPorDefecto();

        LimiteValorDeclaradoExcedidoException ex = Assert.Throws<LimiteValorDeclaradoExcedidoException>(() =>
            CalculadoraTarifasEnvio.Calcular(
                Peso.DesdeKilogramos(4m),
                Dimensiones.Crear(0.4m, 0.3m, 0.2m),
                Dinero.Positivo(1_500_001m),
                reglas));

        Assert.Equal(1_500_001m, ex.ValorDeclaradoActual);
        Assert.Equal(1_500_000m, ex.ValorDeclaradoMaximoPermitido);
    }

    [Fact]
    public void Calcular_DebeReflejarParametrosActualizadosInmediatamente()
    {
        ReglasTarifarias reglasActualizadas = CrearReglasPorDefecto(tarifaBaseCop: 50_000m, tasaIva: 0.21m);

        ResultadoLiquidacion resultado = CalculadoraTarifasEnvio.Calcular(
            Peso.DesdeKilogramos(4m),
            Dimensiones.Crear(0.4m, 0.3m, 0.2m),
            Dinero.Positivo(80_000m),
            reglasActualizadas);

        Assert.Equal(50_000m, resultado.ValorBruto);
        Assert.Equal(500m, resultado.CargoValorDeclarado);
        Assert.Equal(50_500m, resultado.Subtotal);
        Assert.Equal(10_605m, resultado.ValorIva);
        Assert.Equal(61_105m, resultado.Total);
    }

    [Fact]
    public void ReglasTarifarias_DebeLanzarExcepcion_CuandoExistenHuecosEnRangos()
    {
        RangoValorDeclarado[] rangosRotos =
        [
            new RangoValorDeclarado(0m, 100_000m, 0.010m, true, 1),
            new RangoValorDeclarado(200_000m, 1_500_000m, 0.040m, true, 2)
        ];

        Assert.Throws<ConfiguracionTarifariaException>(() =>
            new ReglasTarifarias(5m, 45_000m, 2_000m, 1_500_000m, 1.2m, 0.19m, rangosRotos));
    }
}
