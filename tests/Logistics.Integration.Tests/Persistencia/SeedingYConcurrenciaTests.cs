using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Logistics.Application.DTOs;
using Logistics.Domain.Entities;
using Logistics.Infrastructure.Persistence.Context;
using Logistics.Infrastructure.Persistence.Seeding;
using Logistics.Integration.Tests.Infraestructura;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Logistics.Integration.Tests.Persistencia;

/// <summary>
/// Pruebas de integración contra MySQL real: idempotencia del seeding y concurrencia de consecutivos.
/// </summary>
public class SeedingYConcurrenciaTests : IClassFixture<LogisticsWebApplicationFactory>
{
    private readonly LogisticsWebApplicationFactory _factory;
    private readonly HttpClient _cliente;

    /// <summary>
    /// Inicializa la suite con la fábrica de aplicación.
    /// </summary>
    public SeedingYConcurrenciaTests(LogisticsWebApplicationFactory factory)
    {
        _factory = factory;
        _cliente = factory.CreateClient();
    }

    [Fact]
    public async Task SeedingIdempotente_DebePreservarCambiosManualesEnParametros()
    {
        using IServiceScope alcance = _factory.Services.CreateScope();
        LogisticsDbContext contexto = alcance.ServiceProvider.GetRequiredService<LogisticsDbContext>();

        await contexto.ParametrosTarifarios
            .Where(p => p.Clave == "BASE_FARE_COP")
            .ExecuteUpdateAsync(s => s.SetProperty(p => p.ValorDecimal, 50_000m));

        try
        {
            await SembradorDatosLogistica.SembrarAsync(contexto);

            ParametroTarifario? parametro = await contexto.ParametrosTarifarios
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Clave == "BASE_FARE_COP");

            Assert.NotNull(parametro);
            Assert.Equal(50_000m, parametro!.ValorDecimal);
        }
        finally
        {
            await contexto.ParametrosTarifarios
                .Where(p => p.Clave == "BASE_FARE_COP")
                .ExecuteUpdateAsync(s => s.SetProperty(p => p.ValorDecimal, 45_000m));
        }
    }

    [Fact]
    public async Task CrearEnvio_Con20SolicitudesParalelas_DebeGenerarConsecutivosSinHuecosNiDuplicados()
    {
        HttpResponseMessage loginResp = await _cliente.PostAsJsonAsync(
            "/api/v1/auth/login",
            new AutenticarUsuarioSolicitudDto("admin.logistica", "Admision2026*"));
        loginResp.EnsureSuccessStatusCode();
        UsuarioAutenticadoDto? auth = await loginResp.Content.ReadFromJsonAsync<UsuarioAutenticadoDto>();
        string token = auth!.Token;

        Task<HttpResponseMessage>[] tareas = Enumerable.Range(0, 20)
            .Select(_ => EnviarVentaAsync(token))
            .ToArray();

        HttpResponseMessage[] respuestas = await Task.WhenAll(tareas);

        List<long> remesas = new List<long>(20);
        foreach (HttpResponseMessage resp in respuestas)
        {
            Assert.Equal(HttpStatusCode.Created, resp.StatusCode);
            EnvioRegistradoDto? dto = await resp.Content.ReadFromJsonAsync<EnvioRegistradoDto>();
            Assert.NotNull(dto);
            Assert.Equal(54_085.50m, dto!.Liquidacion.TotalCop);
            Assert.Equal("Carlos Alejandro Maldonado López", dto.Factura.NombreCompletoPagador);
            remesas.Add(dto.NumeroRemesa);
        }

        remesas.Sort();
        Assert.Equal(20, remesas.Distinct().Count());
        for (int i = 1; i < remesas.Count; i++)
            Assert.Equal(remesas[i - 1] + 1, remesas[i]);
    }

    private Task<HttpResponseMessage> EnviarVentaAsync(string token)
    {
        CrearEnvioSolicitudDto solicitud = new CrearEnvioSolicitudDto(
            Remitente: new CrearParticipanteDto(
                "CC", "1020304050", "Carlos", "Alejandro", "Maldonado", "López",
                "11001", "Carrera 7 # 12-34", "3101234567"),
            Destinatario: new CrearParticipanteDto(
                "CE", "CE987654", "María", null, "Gómez", null,
                "05001", "Calle 10 # 45-67", "3207654321"),
            LargoM: 0.4m,
            AnchoM: 0.3m,
            AltoM: 0.2m,
            PesoKg: 4m,
            ValorDeclaradoCop: 80_000m);

        HttpRequestMessage mensaje = new HttpRequestMessage(HttpMethod.Post, "/api/v1/shipments")
        {
            Content = JsonContent.Create(solicitud)
        };
        mensaje.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return _cliente.SendAsync(mensaje);
    }
}
