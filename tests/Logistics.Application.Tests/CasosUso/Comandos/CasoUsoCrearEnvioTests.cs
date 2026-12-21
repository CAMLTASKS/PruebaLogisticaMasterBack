using Logistics.Application.DTOs;
using Logistics.Application.Exceptions;
using Logistics.Application.Ports.Outbound;
using Logistics.Application.UseCases.Comandos.CrearEnvio;
using Logistics.Application.Validators;
using Logistics.Domain.Entities;
using Logistics.Domain.Exceptions;

namespace Logistics.Application.Tests.CasosUso.Comandos;

/// <summary>
/// Pruebas unitarias del caso de uso de creación de envíos con puertos de salida simulados.
/// </summary>
public class CasoUsoCrearEnvioTests
{
    private static CrearEnvioSolicitudDto CrearSolicitudValida(
        decimal largoM = 0.4m,
        decimal anchoM = 0.3m,
        decimal altoM = 0.2m,
        decimal pesoKg = 4m,
        decimal valorDeclaradoCop = 80_000m,
        string ciudadOrigen = "11001",
        string ciudadDestino = "05001") => new(
        Remitente: new CrearParticipanteDto(
            "CC", "1020304050", "Carlos", "Alejandro", "Maldonado", "López",
            ciudadOrigen, "Carrera 7 # 12-34", "3101234567"),
        Destinatario: new CrearParticipanteDto(
            "CE", "CE987654", "María", null, "Gómez", null,
            ciudadDestino, "Calle 10 # 45-67", "3207654321"),
        LargoM: largoM,
        AnchoM: anchoM,
        AltoM: altoM,
        PesoKg: pesoKg,
        ValorDeclaradoCop: valorDeclaradoCop);

    [Fact]
    public async Task EjecutarAsync_DebeLiquidarEnServidorEmitirFacturaAlRemitenteYConfirmarTransaccion()
    {
        FakeRepositorioCiudades repoCiudades = new FakeRepositorioCiudades();
        FakeRepositorioEnvios repoEnvios = new FakeRepositorioEnvios();
        FakeRepositorioFacturas repoFacturas = new FakeRepositorioFacturas();
        FakeGeneradorRemesa generador = new FakeGeneradorRemesa();
        FakeUnidadTrabajo uow = new FakeUnidadTrabajo();
        CasoUsoCrearEnvio casoUso = CrearCasoUso(repoCiudades, repoEnvios, repoFacturas, generador, uow);

        EnvioRegistradoDto resultado = await casoUso.EjecutarAsync(CrearSolicitudValida());

        Assert.Equal(1, repoCiudades.ConsultasPorLote);
        Assert.Equal(1_000_001, resultado.NumeroRemesa);
        Assert.Equal(54_085.50m, resultado.Liquidacion.TotalCop);
        Assert.Equal("FAC-1000001", resultado.Factura.NumeroFactura);
        Assert.Equal("Carlos Alejandro Maldonado López", resultado.Factura.NombreCompletoPagador);
        Assert.Equal("Bogotá, D.C.", resultado.Remitente.NombreCiudad);
        Assert.Equal("Medellín", resultado.Destinatario.NombreCiudad);
        Assert.True(uow.TransaccionIniciada);
        Assert.True(uow.TransaccionConfirmada);
        Assert.False(uow.TransaccionRevertida);
        Assert.Single(repoEnvios.Guardados);
        Assert.Single(repoFacturas.Guardadas);
    }

    [Fact]
    public async Task EjecutarAsync_DebeRechazarCiudadInexistente_SinReservarConsecutivo()
    {
        FakeGeneradorRemesa generador = new FakeGeneradorRemesa();
        FakeUnidadTrabajo uow = new FakeUnidadTrabajo();
        CasoUsoCrearEnvio casoUso = CrearCasoUso(
            new FakeRepositorioCiudades(),
            new FakeRepositorioEnvios(),
            new FakeRepositorioFacturas(),
            generador,
            uow);

        CrearEnvioSolicitudDto solicitud = CrearSolicitudValida(ciudadOrigen: "99999");

        ValidacionEntradaException ex = await Assert.ThrowsAsync<ValidacionEntradaException>(
            () => casoUso.EjecutarAsync(solicitud));
        Assert.True(ex.Errores.ContainsKey("remitente.codigoCiudad"));
        Assert.Equal(0, generador.Llamadas);
        Assert.False(uow.TransaccionIniciada);
    }

    [Fact]
    public async Task EjecutarAsync_DebeLanzarLimiteVolumenExcedido_SinAbrirTransaccion()
    {
        FakeGeneradorRemesa generador = new FakeGeneradorRemesa();
        FakeUnidadTrabajo uow = new FakeUnidadTrabajo();
        CasoUsoCrearEnvio casoUso = CrearCasoUso(
            new FakeRepositorioCiudades(),
            new FakeRepositorioEnvios(),
            new FakeRepositorioFacturas(),
            generador,
            uow);

        CrearEnvioSolicitudDto solicitud = CrearSolicitudValida(largoM: 1.5m, anchoM: 1.0m, altoM: 0.9m);

        await Assert.ThrowsAsync<LimiteVolumenExcedidoException>(() => casoUso.EjecutarAsync(solicitud));
        Assert.Equal(0, generador.Llamadas);
        Assert.False(uow.TransaccionIniciada);
    }

    [Fact]
    public async Task EjecutarAsync_DebeRevertirTransaccion_CuandoFallaPersistencia()
    {
        FakeUnidadTrabajo uow = new FakeUnidadTrabajo { FallarAlGuardar = true };
        CasoUsoCrearEnvio casoUso = CrearCasoUso(
            new FakeRepositorioCiudades(),
            new FakeRepositorioEnvios(),
            new FakeRepositorioFacturas(),
            new FakeGeneradorRemesa(),
            uow);

        await Assert.ThrowsAsync<InvalidOperationException>(() => casoUso.EjecutarAsync(CrearSolicitudValida()));

        Assert.True(uow.TransaccionIniciada);
        Assert.True(uow.TransaccionRevertida);
        Assert.False(uow.TransaccionConfirmada);
    }

    [Fact]
    public async Task EjecutarAsync_DebeRechazarDatosInvalidosDeEntrada()
    {
        CasoUsoCrearEnvio casoUso = CrearCasoUso(
            new FakeRepositorioCiudades(),
            new FakeRepositorioEnvios(),
            new FakeRepositorioFacturas(),
            new FakeGeneradorRemesa(),
            new FakeUnidadTrabajo());

        CrearEnvioSolicitudDto solicitudInvalida = CrearSolicitudValida() with
        {
            Remitente = new CrearParticipanteDto(
                "CC", "ABC", "Carlos1", null, "Maldonado", null,
                "11001", "Calle 10 # 5-20", "310 ABC")
        };

        ValidacionEntradaException ex = await Assert.ThrowsAsync<ValidacionEntradaException>(
            () => casoUso.EjecutarAsync(solicitudInvalida));
        Assert.True(ex.Errores.ContainsKey("remitente.numeroDocumento"));
        Assert.True(ex.Errores.ContainsKey("remitente.primerNombre"));
        Assert.True(ex.Errores.ContainsKey("remitente.telefono"));
    }

    [Fact]
    public async Task EjecutarAsync_ConMismaIdempotencyKey_DebeRetornarRemesaSinDuplicar()
    {
        FakeRepositorioCiudades repoCiudades = new FakeRepositorioCiudades();
        FakeRepositorioEnvios repoEnvios = new FakeRepositorioEnvios();
        FakeRepositorioFacturas repoFacturas = new FakeRepositorioFacturas();
        FakeGeneradorRemesa generador = new FakeGeneradorRemesa();
        FakeUnidadTrabajo uow = new FakeUnidadTrabajo();
        FakeRepositorioIdempotencia repoIdempotencia = new FakeRepositorioIdempotencia();
        CasoUsoCrearEnvio casoUso = CrearCasoUso(
            repoCiudades,
            repoEnvios,
            repoFacturas,
            generador,
            uow,
            repoIdempotencia);

        CrearEnvioSolicitudDto solicitud = CrearSolicitudValida();
        string clave = "idem-12345";

        EnvioRegistradoDto primero = await casoUso.EjecutarAsync(solicitud, clave);
        EnvioRegistradoDto segundo = await casoUso.EjecutarAsync(solicitud, clave);

        Assert.Equal(primero.NumeroRemesa, segundo.NumeroRemesa);
        Assert.Equal(1, generador.Llamadas);
        Assert.Single(repoEnvios.Guardados);
    }

    private static CasoUsoCrearEnvio CrearCasoUso(
        FakeRepositorioCiudades repoCiudades,
        FakeRepositorioEnvios repoEnvios,
        FakeRepositorioFacturas repoFacturas,
        FakeGeneradorRemesa generador,
        FakeUnidadTrabajo uow,
        FakeRepositorioIdempotencia? repoIdempotencia = null) => new(
        new ValidadorCrearEnvio(),
        repoCiudades,
        new FakeRepositorioTarifas(),
        repoEnvios,
        repoFacturas,
        repoIdempotencia ?? new FakeRepositorioIdempotencia(),
        new FakeNotificadorTracking(),
        generador,
        uow,
        new FakeRelojSistema());

    private sealed class FakeRepositorioIdempotencia : IRepositorioIdempotencia
    {
        private readonly Dictionary<string, RegistroIdempotencia> _registros = new(StringComparer.Ordinal);

        public Task<RegistroIdempotencia?> ObtenerPorClaveAsync(string clave, CancellationToken ct = default)
        {
            _registros.TryGetValue(clave, out RegistroIdempotencia? registro);
            return Task.FromResult(registro);
        }

        public Task AgregarAsync(RegistroIdempotencia registro, CancellationToken ct = default)
        {
            _registros[registro.Clave] = registro;
            return Task.CompletedTask;
        }
    }

    private sealed class FakeNotificadorTracking : INotificadorTracking
    {
        public Task NotificarEnvioCreadoAsync(EnvioRegistradoDto envio, CancellationToken ct = default)
            => Task.CompletedTask;

        public Task NotificarSeguimientoActualizadoAsync(EnvioRegistradoDto envio, CancellationToken ct = default)
            => Task.CompletedTask;
    }

    private sealed class FakeRepositorioCiudades : IRepositorioCiudades
    {
        private readonly Dictionary<string, Ciudad> _ciudades = new()
        {
            ["11001"] = new Ciudad("11001", "Bogotá, D.C.", "Bogotá / Cundinamarca"),
            ["05001"] = new Ciudad("05001", "Medellín", "Antioquia")
        };

        public int ConsultasPorLote { get; private set; }

        public Task<IReadOnlyList<Ciudad>> ListarTodasAsync(CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<Ciudad>>(_ciudades.Values.ToList());

        public Task<IReadOnlyDictionary<string, Ciudad>> ObtenerPorCodigosAsync(
            IReadOnlyCollection<string> codigosDane,
            CancellationToken ct = default)
        {
            ConsultasPorLote++;
            Dictionary<string, Ciudad> resultado = new Dictionary<string, Ciudad>(StringComparer.OrdinalIgnoreCase);
            foreach (string codigo in codigosDane)
            {
                if (_ciudades.TryGetValue(codigo, out Ciudad? ciudad))
                    resultado[codigo] = ciudad;
            }

            return Task.FromResult<IReadOnlyDictionary<string, Ciudad>>(resultado);
        }
    }

    private sealed class FakeRepositorioTarifas : IRepositorioConfiguracionTarifaria
    {
        public Task<ReglasTarifarias> ObtenerReglasVigentesAsync(CancellationToken ct = default)
            => Task.FromResult(new ReglasTarifarias(
                5m, 45_000m, 2_000m, 1_500_000m, 1.2m, 0.19m,
                new[]
                {
                    new RangoValorDeclarado(0m, 100_000m, 0.010m, true, 1),
                    new RangoValorDeclarado(100_000m, 500_000m, 0.015m, true, 2),
                    new RangoValorDeclarado(500_000m, 750_000m, 0.025m, true, 3),
                    new RangoValorDeclarado(750_000m, 1_000_000m, 0.030m, true, 4),
                    new RangoValorDeclarado(1_000_000m, 1_500_000m, 0.040m, true, 5)
                }));
        public Task<IReadOnlyList<ParametroTarifario>> ListarParametrosAsync(CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<ParametroTarifario>>([]);
        public Task<ParametroTarifario?> ObtenerParametroPorClaveAsync(string clave, CancellationToken ct = default)
            => Task.FromResult<ParametroTarifario?>(null);
        public Task<IReadOnlyList<RangoValorDeclarado>> ListarRangosAsync(CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<RangoValorDeclarado>>([]);
        public Task<RangoValorDeclarado?> ObtenerRangoPorIdAsync(int id, CancellationToken ct = default)
            => Task.FromResult<RangoValorDeclarado?>(null);
    }

    private sealed class FakeRepositorioEnvios : IRepositorioEnvios
    {
        public List<Envio> Guardados { get; } = [];
        public Task AgregarAsync(Envio envio, CancellationToken ct = default) { Guardados.Add(envio); return Task.CompletedTask; }
        public Task<EnvioRegistradoDto?> ObtenerDetallePorRemesaAsync(long numeroRemesa, CancellationToken ct = default) => Task.FromResult<EnvioRegistradoDto?>(null);
        public Task<Envio?> ObtenerPorRemesaParaActualizarAsync(long numeroRemesa, CancellationToken ct = default) => Task.FromResult<Envio?>(null);
        public Task<ResultadoPaginadoDto<ResumenEnvioDto>> ListarAsync(int pagina, int tamanoPagina, long? numeroRemesa, CancellationToken ct = default)
            => Task.FromResult(new ResultadoPaginadoDto<ResumenEnvioDto>([], pagina, tamanoPagina, 0));
    }

    private sealed class FakeRepositorioFacturas : IRepositorioFacturas
    {
        public List<FacturaVenta> Guardadas { get; } = [];
        public Task AgregarAsync(FacturaVenta factura, CancellationToken ct = default) { Guardadas.Add(factura); return Task.CompletedTask; }
    }

    private sealed class FakeGeneradorRemesa : IGeneradorConsecutivoRemesa
    {
        private long _actual = 1_000_000;
        public int Llamadas { get; private set; }
        public Task<long> ObtenerSiguienteAsync(CancellationToken ct = default) { Llamadas++; return Task.FromResult(++_actual); }
    }

    private sealed class FakeUnidadTrabajo : IUnidadTrabajo
    {
        public bool TransaccionIniciada { get; private set; }
        public bool TransaccionConfirmada { get; private set; }
        public bool TransaccionRevertida { get; private set; }
        public bool FallarAlGuardar { get; init; }

        public Task IniciarTransaccionAsync(CancellationToken ct = default) { TransaccionIniciada = true; return Task.CompletedTask; }
        public Task ConfirmarTransaccionAsync(CancellationToken ct = default) { TransaccionConfirmada = true; return Task.CompletedTask; }
        public Task RevertirTransaccionAsync(CancellationToken ct = default) { TransaccionRevertida = true; return Task.CompletedTask; }
        public Task<int> GuardarCambiosAsync(CancellationToken ct = default)
        {
            if (FallarAlGuardar) throw new InvalidOperationException("Error simulado de BD.");
            return Task.FromResult(2);
        }
    }

    private sealed class FakeRelojSistema : IRelojSistema
    {
        public DateTime UtcAhora => new(2026, 12, 19, 20, 0, 0, DateTimeKind.Utc);
    }
}
