using System.Reflection;
using Microsoft.OpenApi.Models;

namespace Logistics.Api.Extensions;

/// <summary>
/// Extensiones de configuración de Swagger / OpenAPI con soporte de autorización Bearer JWT.
/// </summary>
public static class ExtensionesSwagger
{
    /// <summary>
    /// Registra SwaggerGen con documentación API v1, comentarios XML y esquema Bearer JWT para pruebas directas.
    /// </summary>
    public static IServiceCollection AgregarSwaggerConJwt(this IServiceCollection servicios)
    {
        servicios.AddEndpointsApiExplorer();
        servicios.AddSwaggerGen(opciones =>
        {
            opciones.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Logistics API — Admisión, Liquidación y Facturación",
                Version = "v1",
                Description = "API REST en Arquitectura Hexagonal (.NET 9 + MySQL + JWT)."
            });

            string[] archivosXml =
            [
                $"{Assembly.GetExecutingAssembly().GetName().Name}.xml",
                "Logistics.Application.xml"
            ];

            foreach (string archivoXml in archivosXml)
            {
                string rutaXml = Path.Combine(AppContext.BaseDirectory, archivoXml);
                if (File.Exists(rutaXml))
                    opciones.IncludeXmlComments(rutaXml);
            }

            OpenApiSecurityScheme esquemaBearer = new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Description = "Ingrese el token JWT en formato: Bearer {token}",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            };

            opciones.AddSecurityDefinition("Bearer", esquemaBearer);
            opciones.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                [esquemaBearer] = Array.Empty<string>()
            });
        });

        return servicios;
    }
}
