using Logistics.Api.Extensions;
using Logistics.Api.Hubs;
using Logistics.Api.Middleware;
using Logistics.Application.Extensions;
using Logistics.Infrastructure.Extensions;
using Logistics.Infrastructure.Persistence.Context;
using Logistics.Infrastructure.Persistence.Seeding;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Registro modular por capas (Hexagonal)
builder.Services.AgregarAplicacion();
builder.Services.AgregarInfraestructura(builder.Configuration);
builder.Services.AgregarCapaApi(builder.Configuration);

WebApplication app = builder.Build();

// Carga inicial idempotente solo-inserción (no sobrescribe cambios manuales en BD)
bool ejecutarSeeder = app.Configuration.GetValue<bool?>("Database:RunSeederOnStartup") ?? true;
if (ejecutarSeeder)
{
    using IServiceScope alcance = app.Services.CreateScope();
    LogisticsDbContext contexto = alcance.ServiceProvider.GetRequiredService<LogisticsDbContext>();
    await SembradorDatosLogistica.SembrarAsync(contexto);
}

// Orden estricto del pipeline HTTP (RFC 7807 -> Trazabilidad -> CORS -> HTTPS -> RateLimit -> Auth -> Controllers)
app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseMiddleware<MiddlewareTrazabilidadYSeguridad>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors(ExtensionesApi.PoliticaCorsFrontend);
app.UseHttpsRedirection();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapHealthChecks("/health").AllowAnonymous();
app.MapControllers();
app.MapHub<TrackingHub>("/hubs/tracking");

app.Run();

/// <summary>
/// Punto de entrada parcial expuesto para pruebas de integración con <c>WebApplicationFactory</c>.
/// </summary>
public partial class Program
{
}
