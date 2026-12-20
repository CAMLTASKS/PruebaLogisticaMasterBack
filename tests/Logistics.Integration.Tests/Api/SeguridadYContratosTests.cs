using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Logistics.Application.DTOs;
using Logistics.Integration.Tests.Infraestructura;
using Microsoft.AspNetCore.Mvc;

namespace Logistics.Integration.Tests.Api;

/// <summary>
/// Pruebas de integración de seguridad JWT, códigos HTTP semánticos (401/422) y contratos RFC 7807.
/// </summary>
public class SeguridadYContratosTests : IClassFixture<LogisticsWebApplicationFactory>
{
    private readonly HttpClient _cliente;

    /// <summary>
    /// Inicializa el cliente HTTP conectado al host de pruebas.
    /// </summary>
    public SeguridadYContratosTests(LogisticsWebApplicationFactory factory)
    {
        _cliente = factory.CreateClient();
    }

    [Fact]
    public async Task Health_DebeRetornar200HealthySinToken()
    {
        HttpResponseMessage respuesta = await _cliente.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
    }

    [Theory]
    [InlineData("/api/v1/pricing/configuration")]
    [InlineData("/api/v1/cities")]
    [InlineData("/api/v1/shipments")]
    public async Task EndpointsProtegidos_DebenRetornar401ProblemDetails_SinToken(string ruta)
    {
        HttpResponseMessage respuesta = await _cliente.GetAsync(ruta);

        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
        ProblemDetails? problem = await respuesta.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.NotNull(problem);
        Assert.Equal(401, problem!.Status);
    }

    [Fact]
    public async Task Login_DebeRetornarTokenJwt_ConCredencialesSemilla()
    {
        HttpResponseMessage respuesta = await _cliente.PostAsJsonAsync(
            "/api/v1/auth/login",
            new AutenticarUsuarioSolicitudDto("admin.logistica", "Admision2026*"));

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        UsuarioAutenticadoDto? dto = await respuesta.Content.ReadFromJsonAsync<UsuarioAutenticadoDto>();
        Assert.NotNull(dto);
        Assert.False(string.IsNullOrWhiteSpace(dto!.Token));
        Assert.Equal("Bearer", dto.TipoToken);
    }

    [Fact]
    public async Task Login_DebeRetornar401_ConClaveIncorrecta()
    {
        HttpResponseMessage respuesta = await _cliente.PostAsJsonAsync(
            "/api/v1/auth/login",
            new AutenticarUsuarioSolicitudDto("admin.logistica", "ClaveErronea123"));

        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
    }

    [Fact]
    public async Task CrearEnvio_DebeRetornar422ProblemDetails_CuandoSuperaVolumenOValorDeclarado()
    {
        string token = await ObtenerTokenAsync();
        using HttpRequestMessage reqVolumen = CrearPeticionEnvio(token, largoM: 1.5m, anchoM: 1.0m, altoM: 0.9m, valorDeclarado: 80_000m);
        HttpResponseMessage respVolumen = await _cliente.SendAsync(reqVolumen);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, respVolumen.StatusCode);
        ProblemDetails? problemVol = await respVolumen.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.NotNull(problemVol);
        Assert.Equal(422, problemVol!.Status);
        Assert.True(problemVol.Extensions.ContainsKey("calculatedVolume"));

        using HttpRequestMessage reqValor = CrearPeticionEnvio(token, largoM: 0.4m, anchoM: 0.3m, altoM: 0.2m, valorDeclarado: 1_500_001m);
        HttpResponseMessage respValor = await _cliente.SendAsync(reqValor);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, respValor.StatusCode);
        ProblemDetails? problemVal = await respValor.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.NotNull(problemVal);
        Assert.Equal(422, problemVal!.Status);
        Assert.True(problemVal.Extensions.ContainsKey("currentDeclaredValue"));
    }

    private async Task<string> ObtenerTokenAsync()
    {
        HttpResponseMessage respuesta = await _cliente.PostAsJsonAsync(
            "/api/v1/auth/login",
            new AutenticarUsuarioSolicitudDto("admin.logistica", "Admision2026*"));
        respuesta.EnsureSuccessStatusCode();
        UsuarioAutenticadoDto? dto = await respuesta.Content.ReadFromJsonAsync<UsuarioAutenticadoDto>();
        return dto!.Token;
    }

    private static HttpRequestMessage CrearPeticionEnvio(
        string token,
        decimal largoM,
        decimal anchoM,
        decimal altoM,
        decimal valorDeclarado)
    {
        CrearEnvioSolicitudDto solicitud = new CrearEnvioSolicitudDto(
            Remitente: new CrearParticipanteDto(
                "CC", "1020304050", "Carlos", "Alejandro", "Maldonado", "López",
                "11001", "Carrera 7 # 12-34", "3101234567"),
            Destinatario: new CrearParticipanteDto(
                "CE", "CE987654", "María", null, "Gómez", null,
                "05001", "Calle 10 # 45-67", "3207654321"),
            LargoM: largoM,
            AnchoM: anchoM,
            AltoM: altoM,
            PesoKg: 4m,
            ValorDeclaradoCop: valorDeclarado);

        HttpRequestMessage mensaje = new HttpRequestMessage(HttpMethod.Post, "/api/v1/shipments")
        {
            Content = JsonContent.Create(solicitud)
        };
        mensaje.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return mensaje;
    }
}
