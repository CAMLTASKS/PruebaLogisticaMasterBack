using Logistics.Domain.Entities;
using Logistics.Domain.Exceptions;
using Logistics.Domain.ValueObjects;

namespace Logistics.Domain.Tests.Entidades;

/// <summary>
/// Pruebas unitarias de validación de campos de entrada y emisión de factura al remitente.
/// </summary>
public class ValidacionEnvioTests
{
    private static ReglasTarifarias CrearReglas() => new(
        5m,
        45_000m,
        2_000m,
        1_500_000m,
        1.2m,
        0.19m,
        new[]
        {
            new RangoValorDeclarado(0m, 100_000m, 0.010m, true, 1),
            new RangoValorDeclarado(100_000m, 500_000m, 0.015m, true, 2),
            new RangoValorDeclarado(500_000m, 750_000m, 0.025m, true, 3),
            new RangoValorDeclarado(750_000m, 1_000_000m, 0.030m, true, 4),
            new RangoValorDeclarado(1_000_000m, 1_500_000m, 0.040m, true, 5)
        });

    [Fact]
    public void NombrePersona_DebePermitirTildesEnieYEspaciosInternos()
    {
        NombrePersona nombre = NombrePersona.Crear("José", "Ángel", "De la Rosa", "Muñoz");

        Assert.Equal("José Ángel De la Rosa Muñoz", nombre.NombreCompleto);
    }

    [Theory]
    [InlineData("Carlos1", "Pérez")]
    [InlineData("Carlos", "Pérez@")]
    [InlineData("", "Pérez")]
    [InlineData("Carlos", "")]
    public void NombrePersona_DebeRechazarDigitosSimbolosOCamposObligatoriosVacios(string primerNombre, string primerApellido)
    {
        Assert.Throws<ReglaDominioException>(() =>
            NombrePersona.Crear(primerNombre, null, primerApellido, null));
    }

    [Theory]
    [InlineData(TipoDocumento.CC, "1020304050")]
    [InlineData(TipoDocumento.NIT, "900123456")]
    [InlineData(TipoDocumento.CE, "CE123456")]
    [InlineData(TipoDocumento.Pasaporte, "AB1234567")]
    public void NumeroDocumento_DebeAceptarFormatosValidos(TipoDocumento tipo, string valor)
    {
        NumeroDocumento doc = NumeroDocumento.Crear(tipo, valor);
        Assert.Equal(tipo, doc.Tipo);
    }

    [Theory]
    [InlineData(TipoDocumento.CC, "ABC12345")]
    [InlineData(TipoDocumento.CC, "123")]
    [InlineData(TipoDocumento.NIT, "12345")]
    [InlineData(TipoDocumento.CE, "12")]
    public void NumeroDocumento_DebeRechazarFormatosInvalidos(TipoDocumento tipo, string valor)
    {
        Assert.Throws<ReglaDominioException>(() => NumeroDocumento.Crear(tipo, valor));
    }

    [Theory]
    [InlineData("3001234567")]
    [InlineData("6012345")]
    public void Telefono_DebeAceptarSoloDigitos(string telefono)
    {
        Telefono vo = Telefono.Crear(telefono);
        Assert.Equal(telefono, vo.Valor);
    }

    [Theory]
    [InlineData("300 123 4567")]
    [InlineData("300123456A")]
    [InlineData("12345")]
    public void Telefono_DebeRechazarEspaciosLetrasOLongitudInvalida(string telefono)
    {
        Assert.Throws<ReglaDominioException>(() => Telefono.Crear(telefono));
    }

    [Fact]
    public void Direccion_DebePermitirAlfanumericosNumeralYGuion()
    {
        Direccion direccion = Direccion.Crear("Calle 26 # 68-90");
        Assert.Equal("Calle 26 # 68-90", direccion.Valor);
    }

    [Fact]
    public void FacturaVenta_DebeEmitirseSiempreANombreDelRemitente()
    {
        ParticipanteEnvio remitente = ParticipanteEnvio.Crear(
            NumeroDocumento.Crear(TipoDocumento.CC, "1020304050"),
            NombrePersona.Crear("Carlos", "Alejandro", "Maldonado", "López"),
            "11001",
            Direccion.Crear("Carrera 7 # 12-34"),
            Telefono.Crear("3101234567"));

        ParticipanteEnvio destinatario = ParticipanteEnvio.Crear(
            NumeroDocumento.Crear(TipoDocumento.CE, "CE987654"),
            NombrePersona.Crear("María", null, "Gómez", null),
            "05001",
            Direccion.Crear("Calle 10 # 45-67"),
            Telefono.Crear("3207654321"));

        Envio envio = Envio.Crear(
            NumeroRemesa.Crear(1_000_001),
            remitente,
            destinatario,
            Dimensiones.Crear(0.4m, 0.3m, 0.2m),
            Peso.DesdeKilogramos(4m),
            Dinero.Positivo(80_000m),
            CrearReglas(),
            DateTime.UtcNow);

        FacturaVenta factura = FacturaVenta.EmitirParaRemitente(envio, "FAC-1000001", DateTime.UtcNow);

        Assert.Equal(envio.Id, factura.EnvioId);
        Assert.Equal("1020304050", factura.NumeroDocumentoPagador);
        Assert.Equal("Carlos Alejandro Maldonado López", factura.NombreCompletoPagador);
        Assert.Equal("11001", factura.CodigoCiudadPagador);
        Assert.Equal("Carrera 7 # 12-34", factura.DireccionPagador);
        Assert.Equal("3101234567", factura.TelefonoPagador);
        Assert.Equal(45_000m, factura.ValorBruto);
        Assert.Equal(8_635.50m, factura.ValorIva);
        Assert.Equal(54_085.50m, factura.ValorTotal);
    }
}
