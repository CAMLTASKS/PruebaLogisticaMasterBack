using Logistics.Application.Ports.Outbound;
using Logistics.Infrastructure.Persistence.Context;
using Logistics.Infrastructure.Persistence.Repositories;
using Logistics.Infrastructure.Persistence.Sequences;
using Logistics.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Logistics.Infrastructure.Extensions;

/// <summary>
/// Registro modular de dependencias de la capa de Infraestructura respetando los ciclos de vida recomendados.
/// </summary>
public static class InyeccionDependenciasInfraestructura
{
    /// <summary>
    /// Registra DbContext MySQL (Pomelo), repositorios, unidad de trabajo, generador de remesas y seguridad JWT/BCrypt.
    /// </summary>
    public static IServiceCollection AgregarInfraestructura(
        this IServiceCollection servicios,
        IConfiguration configuracion)
    {
        string cadenaConexion = configuracion.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("No se encontró la cadena de conexión 'DefaultConnection'.");

        // DbContext y adaptadores de persistencia: Scoped (aislamiento transaccional por petición HTTP)
        servicios.AddDbContext<LogisticsDbContext>(opciones =>
            opciones.UseMySql(cadenaConexion, ServerVersion.AutoDetect(cadenaConexion)));

        servicios.AddScoped<IUnidadTrabajo, UnidadTrabajoEfCore>();
        servicios.AddScoped<IGeneradorConsecutivoRemesa, GeneradorConsecutivoRemesaMySql>();
        servicios.AddScoped<IRepositorioEnvios, RepositorioEnviosEfCore>();
        servicios.AddScoped<IRepositorioFacturas, RepositorioFacturasEfCore>();
        servicios.AddScoped<IRepositorioConfiguracionTarifaria, RepositorioConfiguracionTarifariaEfCore>();
        servicios.AddScoped<IRepositorioCiudades, RepositorioCiudadesEfCore>();
        servicios.AddScoped<IRepositorioUsuarios, RepositorioUsuariosEfCore>();
        servicios.AddScoped<IRepositorioAuditoria, RepositorioAuditoriaEfCore>();
        servicios.AddScoped<IRepositorioIdempotencia, RepositorioIdempotenciaEfCore>();

        // Opciones JWT y servicios criptográficos sin estado: Singleton
        servicios.Configure<ConfiguracionJwt>(configuracion.GetSection(ConfiguracionJwt.Seccion));
        servicios.AddSingleton<IEncriptadorContrasena, EncriptadorContrasenaBCrypt>();
        servicios.AddSingleton<IGeneradorTokenJwt, GeneradorTokenJwt>();
        servicios.AddSingleton<IRelojSistema, RelojSistema>();

        return servicios;
    }
}
