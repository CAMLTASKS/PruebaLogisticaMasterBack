using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace Logistics.Integration.Tests.Infraestructura;

/// <summary>
/// Fábrica de servidor en memoria para pruebas de integración reales contra MySQL en WSL.
/// </summary>
public sealed class LogisticsWebApplicationFactory : WebApplicationFactory<Program>
{
    /// <inheritdoc />
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.ConfigureAppConfiguration((_, config) =>
        {
            Dictionary<string, string?> overrides = new Dictionary<string, string?>
            {
                ["Security:LoginRateLimitPerMinute"] = "100"
            };
            config.AddInMemoryCollection(overrides);
        });
    }
}
