using Logistics.Application.DTOs;
using Logistics.Application.Ports.Inbound;
using Logistics.Application.UseCases.Comandos.ActualizarSeguimiento;
using Logistics.Application.UseCases.Comandos.AdminParametrias;
using Logistics.Application.UseCases.Comandos.AdminUsuarios;
using Logistics.Application.UseCases.Comandos.AutenticarUsuario;
using Logistics.Application.UseCases.Comandos.CrearEnvio;
using Logistics.Application.UseCases.Consultas.ListarCiudades;
using Logistics.Application.UseCases.Consultas.ListarEnvios;
using Logistics.Application.UseCases.Consultas.ObtenerConfiguracionTarifaria;
using Logistics.Application.UseCases.Consultas.ObtenerEnvioPorRemesa;
using Logistics.Application.Validators;
using Microsoft.Extensions.DependencyInjection;

namespace Logistics.Application.Extensions;

/// <summary>
/// Registro modular de dependencias de la capa de Aplicación respetando los ciclos de vida recomendados.
/// </summary>
public static class InyeccionDependenciasAplicacion
{
    /// <summary>
    /// Registra validadores de entrada (Transient) y casos de uso de Comandos y Consultas (Scoped).
    /// </summary>
    public static IServiceCollection AgregarAplicacion(this IServiceCollection servicios)
    {
        // Validadores sin estado: Transient para recolección inmediata
        servicios.AddTransient<IValidadorEntrada<ParametrosPaginacionDto>, ValidadorPaginacion>();
        servicios.AddTransient<IValidadorEntrada<CrearEnvioSolicitudDto>, ValidadorCrearEnvio>();
        servicios.AddTransient<IValidadorEntrada<AutenticarUsuarioSolicitudDto>, ValidadorAutenticarUsuario>();
        servicios.AddTransient<IValidadorEntrada<ConsultaEnviosDto>, ValidadorConsultaEnvios>();
        servicios.AddTransient<IValidadorEntrada<ActualizarSeguimientoSolicitudDto>, ValidadorActualizarSeguimiento>();
        servicios.AddTransient<IValidadorEntrada<CrearUsuarioSolicitudDto>, ValidadorCrearUsuario>();

        // Casos de uso de escritura (Comandos): Scoped por petición HTTP
        servicios.AddScoped<ICasoUsoCrearEnvio, CasoUsoCrearEnvio>();
        servicios.AddScoped<ICasoUsoAutenticarUsuario, CasoUsoAutenticarUsuario>();
        servicios.AddScoped<ICasoUsoActualizarSeguimientoEnvio, CasoUsoActualizarSeguimientoEnvio>();
        servicios.AddScoped<ICasoUsoAdminParametrias, CasoUsoAdminParametrias>();
        servicios.AddScoped<ICasoUsoAdminUsuarios, CasoUsoAdminUsuarios>();

        // Casos de uso de lectura (Consultas): Scoped por petición HTTP
        servicios.AddScoped<ICasoUsoObtenerConfiguracionTarifaria, CasoUsoObtenerConfiguracionTarifaria>();
        servicios.AddScoped<ICasoUsoListarEnvios, CasoUsoListarEnvios>();
        servicios.AddScoped<ICasoUsoObtenerEnvioPorRemesa, CasoUsoObtenerEnvioPorRemesa>();
        servicios.AddScoped<ICasoUsoListarCiudades, CasoUsoListarCiudades>();

        return servicios;
    }
}
