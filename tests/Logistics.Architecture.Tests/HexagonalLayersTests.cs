using System.Reflection;
using NetArchTest.Rules;

namespace Logistics.Architecture.Tests;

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

    [Fact]
    public void Domain_MustNotReference_AnyOtherLayer()
    {
        var forbidden = new[]
        {
            ApplicationNamespace,
            InfrastructureNamespace,
            ApiNamespace,
            EfCoreNamespace
        };

        var result = Types.InAssembly(DomainAssembly)
            .ShouldNot()
            .HaveDependencyOnAny(forbidden)
            .GetResult();

        Assert.True(result.IsSuccessful, "Domain layer contains forbidden external dependencies.");
        AssertNoForbiddenAssemblyReferences(DomainAssembly, forbidden);
    }

    [Fact]
    public void Application_MustNotReference_InfrastructureOrApi()
    {
        var forbidden = new[]
        {
            InfrastructureNamespace,
            ApiNamespace,
            EfCoreNamespace
        };

        var result = Types.InAssembly(ApplicationAssembly)
            .ShouldNot()
            .HaveDependencyOnAny(forbidden)
            .GetResult();

        Assert.True(result.IsSuccessful, "Application layer depends on Infrastructure, Api, or EF Core.");
        AssertNoForbiddenAssemblyReferences(ApplicationAssembly, forbidden);
    }

    [Fact]
    public void Infrastructure_MustNotReference_Api()
    {
        var forbidden = new[] { ApiNamespace };

        var result = Types.InAssembly(InfrastructureAssembly)
            .ShouldNot()
            .HaveDependencyOnAny(forbidden)
            .GetResult();

        Assert.True(result.IsSuccessful, "Infrastructure layer depends on Api.");
        AssertNoForbiddenAssemblyReferences(InfrastructureAssembly, forbidden);
    }

    private static void AssertNoForbiddenAssemblyReferences(Assembly assembly, string[] forbiddenPrefixes)
    {
        var referencedNames = assembly.GetReferencedAssemblies()
            .Select(r => r.Name ?? string.Empty)
            .ToArray();

        foreach (var prefix in forbiddenPrefixes)
        {
            Assert.DoesNotContain(
                referencedNames,
                name => name.Equals(prefix, StringComparison.OrdinalIgnoreCase)
                        || name.StartsWith($"{prefix}.", StringComparison.OrdinalIgnoreCase));
        }
    }
}
