using Logistics.Application.DTOs;
using Logistics.Application.Exceptions;
using Logistics.Application.Ports.Outbound;
using Logistics.Application.UseCases.Consultas.ListarCiudades;
using Logistics.Application.UseCases.Consultas.ListarEnvios;
using Logistics.Application.UseCases.Consultas.ObtenerConfiguracionTarifaria;
using Logistics.Application.UseCases.Consultas.ObtenerEnvioPorRemesa;
using Logistics.Application.Validators;
using Logistics.Domain.Entities;

namespace Logistics.Application.Tests.CasosUso.Consultas;

/// <summary>
/// Pruebas unitarias de los casos de uso independientes de lectura (Consultas) y validación de paginación.
/// </summary>
public class CasosUsoLecturaTests
{
    [Fact]
    public async Task ObtenerConfiguracionTarifaria_DebeRetornarParametrosYRangosVigentes()
    {
        CasoUsoObtenerConfiguracionTarifaria casoUso = new CasoUsoObtenerConfiguracionTarifaria(new FakeRepositorioTarifas());

        ConfiguracionTarifariaDto dto = await casoUso.EjecutarAsync();

        Assert.Equal(45_000m, dto.TarifaBaseCop);
        Assert.Equal(0.19m, dto.TasaIva);
        Assert.Equal(5, dto.Rangos.Count);
    }

    [Theory]
    [InlineData(0, 20)]
    [InlineData(1, 0)]
    [InlineData(1, 101)]
    public async Task ListarEnvios_DebeRechazarPaginacionFueraDeRango(int pagina, int tamanoPagina)
    {
        ValidadorPaginacion validadorPaginacion = new ValidadorPaginacion();
        CasoUsoListarEnvios casoUso = new CasoUsoListarEnvios(
            new ValidadorConsultaEnvios(validadorPaginacion),
            new FakeRepositorioEnvios());

        await Assert.ThrowsAsync<ValidacionEntradaException>(() =>
            casoUso.EjecutarAsync(new ConsultaEnviosDto(new ParametrosPaginacionDto(pagina, tamanoPagina))));
    }

    [Fact]
    public async Task ListarEnvios_DebeRechazarFiltroRemesaMenorAInicial()
    {
        ValidadorPaginacion validadorPaginacion = new ValidadorPaginacion();
        CasoUsoListarEnvios casoUso = new CasoUsoListarEnvios(
            new ValidadorConsultaEnvios(validadorPaginacion),
            new FakeRepositorioEnvios());

        await Assert.ThrowsAsync<ValidacionEntradaException>(() =>
            casoUso.EjecutarAsync(new ConsultaEnviosDto(new ParametrosPaginacionDto(1, 20), NumeroRemesa: 999_999)));
    }

    [Fact]
    public async Task ObtenerEnvioPorRemesa_DebeLanzarNoEncontrado_CuandoNoExiste()
    {
        CasoUsoObtenerEnvioPorRemesa casoUso = new CasoUsoObtenerEnvioPorRemesa(new FakeRepositorioEnvios());

        await Assert.ThrowsAsync<RecursoNoEncontradoException>(() => casoUso.EjecutarAsync(1_000_001));
    }

    [Fact]
    public async Task ObtenerEnvioPorRemesa_DebeRechazarNumeroMenorAInicial()
    {
        CasoUsoObtenerEnvioPorRemesa casoUso = new CasoUsoObtenerEnvioPorRemesa(new FakeRepositorioEnvios());

        await Assert.ThrowsAsync<ValidacionEntradaException>(() => casoUso.EjecutarAsync(999_999));
    }

    [Fact]
    public async Task ListarCiudades_DebeRetornarCiudadesOrdenadasAlfabeticamente()
    {
        CasoUsoListarCiudades casoUso = new CasoUsoListarCiudades(new FakeRepositorioCiudades());

        IReadOnlyList<CiudadDto> ciudades = await casoUso.EjecutarAsync();

        Assert.Equal(["Bogotá, D.C.", "Cali", "Medellín"], ciudades.Select(c => c.Nombre).ToArray());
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
        public Task AgregarAsync(Envio envio, CancellationToken ct = default) => Task.CompletedTask;
        public Task<EnvioRegistradoDto?> ObtenerDetallePorRemesaAsync(long numeroRemesa, CancellationToken ct = default)
            => Task.FromResult<EnvioRegistradoDto?>(null);
        public Task<Envio?> ObtenerPorRemesaParaActualizarAsync(long numeroRemesa, CancellationToken ct = default)
            => Task.FromResult<Envio?>(null);
        public Task<ResultadoPaginadoDto<ResumenEnvioDto>> ListarAsync(int pagina, int tamanoPagina, long? numeroRemesa, CancellationToken ct = default)
            => Task.FromResult(new ResultadoPaginadoDto<ResumenEnvioDto>([], pagina, tamanoPagina, 0));
    }

    private sealed class FakeRepositorioCiudades : IRepositorioCiudades
    {
        public Task<IReadOnlyList<Ciudad>> ListarTodasAsync(CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<Ciudad>>(
            [
                new Ciudad("05001", "Medellín", "Antioquia"),
                new Ciudad("11001", "Bogotá, D.C.", "Bogotá / Cundinamarca"),
                new Ciudad("76001", "Cali", "Valle del Cauca")
            ]);

        public Task<IReadOnlyDictionary<string, Ciudad>> ObtenerPorCodigosAsync(
            IReadOnlyCollection<string> codigosDane,
            CancellationToken ct = default)
            => Task.FromResult<IReadOnlyDictionary<string, Ciudad>>(new Dictionary<string, Ciudad>());
    }
}
