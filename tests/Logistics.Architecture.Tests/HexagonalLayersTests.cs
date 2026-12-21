using System.Reflection;
using NetArchTest.Rules;

namespace Logistics.Architecture.Tests;

/// <summary>
/// Pruebas automatizadas de pureza de Arquitectura Hexagonal mediante NetArchTest y metadatos de ensamblados.
/// </summary>
public class HexagonalLayersTests
{
    private const string DomainNamespace = "Logistics.Domain";
    private const string ApplicationNamespace = "Logistics.Application";
    private const string InfrastructureNamespace = "Logistics.Infrastructure";
    private const string ApiNamespace = "Logistics.Api";
    private const string EfCoreNamespace = "Microsoft.EntityFrameworkCore";

    private static readonly Assembly DomainAssembly = Assembly.Load(DomainNamespace);
    private static readonly Assembly ApplicationAssembly = Assembly.Load(ApplicationNamespace);
    private static readonly Assembly InfrastructureAssembly = Assembly.Load(InfrastructureNamespace);
    private static readonly Assembly ApiAssembly = Assembly.Load(ApiNamespace);

    /// <summary>
    /// Verifica que el ensamblado de Dominio no dependa de Application, Infrastructure, Api ni EF Core.
    /// </summary>
    [Fact]
    public void Domain_MustNotReference_AnyOtherLayer()
    {
        string[] forbidden =
        [
            ApplicationNamespace,
            InfrastructureNamespace,
            ApiNamespace,
            EfCoreNamespace
        ];

        TestResult result = Types.InAssembly(DomainAssembly)
            .ShouldNot()
            .HaveDependencyOnAny(forbidden)
            .GetResult();

        Assert.True(result.IsSuccessful, "Domain layer contains forbidden external dependencies.");
        AssertNoForbiddenAssemblyReferences(DomainAssembly, forbidden);
    }

    /// <summary>
    /// Verifica que la capa de Aplicación no dependa de Infrastructure, Api ni EF Core.
    /// </summary>
    [Fact]
    public void Application_MustNotReference_InfrastructureOrApi()
    {
        string[] forbidden =
        [
            InfrastructureNamespace,
            ApiNamespace,
            EfCoreNamespace
        ];

        TestResult result = Types.InAssembly(ApplicationAssembly)
            .ShouldNot()
            .HaveDependencyOnAny(forbidden)
            .GetResult();

        Assert.True(result.IsSuccessful, "Application layer depends on Infrastructure, Api, or EF Core.");
        AssertNoForbiddenAssemblyReferences(ApplicationAssembly, forbidden);
    }

    /// <summary>
    /// Verifica que la capa de Infraestructura no dependa de la capa Api.
    /// </summary>
    [Fact]
    public void Infrastructure_MustNotReference_Api()
    {
        string[] forbidden = [ApiNamespace];

        TestResult result = Types.InAssembly(InfrastructureAssembly)
            .ShouldNot()
            .HaveDependencyOnAny(forbidden)
            .GetResult();

        Assert.True(result.IsSuccessful, "Infrastructure layer depends on Api.");
        AssertNoForbiddenAssemblyReferences(InfrastructureAssembly, forbidden);
    }

    /// <summary>
    /// Verifica que el Dominio permanezca libre de dependencias web, serialización JSON o librerías criptográficas.
    /// </summary>
    [Fact]
    public void Domain_MustRemainPureFromFrameworks()
    {
        string[] forbidden =
        [
            "Microsoft.AspNetCore",
            "System.Text.Json",
            "BCrypt"
        ];

        TestResult result = Types.InAssembly(DomainAssembly)
            .ShouldNot()
            .HaveDependencyOnAny(forbidden)
            .GetResult();

        Assert.True(result.IsSuccessful, "Domain layer depends on external framework packages.");
        AssertNoForbiddenAssemblyReferences(DomainAssembly, forbidden);
    }

    /// <summary>
    /// Verifica que los controladores API solo consuman puertos de Aplicación y nunca acoplen persistencia de Infraestructura.
    /// </summary>
    [Fact]
    public void ApiControllers_MustNotReference_InfrastructurePersistence()
    {
        string[] forbidden =
        [
            "Logistics.Infrastructure.Persistence",
            EfCoreNamespace
        ];

        TestResult result = Types.InAssembly(ApiAssembly)
            .That()
            .ResideInNamespace("Logistics.Api.Controllers")
            .ShouldNot()
            .HaveDependencyOnAny(forbidden)
            .GetResult();

        Assert.True(result.IsSuccessful, "API controllers directly reference Infrastructure.Persistence or EF Core.");
    }

    private static void AssertNoForbiddenAssemblyReferences(Assembly assembly, string[] forbiddenPrefixes)
    {
        string[] referencedNames = assembly.GetReferencedAssemblies()
            .Select(r => r.Name ?? string.Empty)
            .ToArray();

        foreach (string prefix in forbiddenPrefixes)
        {
            Assert.DoesNotContain(
                referencedNames,
                name => name.Equals(prefix, StringComparison.OrdinalIgnoreCase)
                        || name.StartsWith($"{prefix}.", StringComparison.OrdinalIgnoreCase));
        }
    }
}
