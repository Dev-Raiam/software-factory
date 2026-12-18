using System.Reflection;
using Irrigacao.Api.Setup;
using NetArchTest.Rules;

namespace Irrigacao.Arquitetura.Tests;

public sealed class ApiAssemblyDependenciesTests
{
    private const string FeaturesNamespace = "Irrigacao.Api.Features";
    private const string DomainNamespace = "Irrigacao.Api.Domain";
    private const string InfraNamespace = "Irrigacao.Api.Infra";
    private const string InfraDataNamespace = "Irrigacao.Api.Infra.Data";
    private const string SetupNamespace = "Irrigacao.Api.Setup";

    private static readonly Assembly ApiAssembly = typeof(ApiConfig).Assembly;

    [Fact]
    public void Dominio_e_infra_nao_dependem_de_features()
    {
        var result = TypesIn(DomainNamespace, InfraNamespace)
            .ShouldNot()
            .HaveDependencyOnAny(FeaturesNamespace)
            .GetResult();

        AssertSuccessful(result, "Domain/ e Infra/ não podem depender de Features/ (Princípio IV)");
    }

    [Fact]
    public void Raiz_de_features_nao_depende_de_nenhuma_feature()
    {
        var featureNamespaces = FindFeatureNamespaces();
        if (featureNamespaces.Count == 0)
        {
            return;
        }

        var result = Types
            .InAssembly(ApiAssembly)
            .That()
            .ResideInNamespaceMatching($"^{Regex(FeaturesNamespace)}$")
            .ShouldNot()
            .HaveDependencyOnAny([.. featureNamespaces])
            .GetResult();

        AssertSuccessful(
            result,
            "A raiz de Features/ não pode depender de nenhuma feature (Princípio IV)"
        );
    }

    [Fact]
    public void Feature_nao_depende_de_outra_feature()
    {
        var featureNamespaces = FindFeatureNamespaces();
        var violations = featureNamespaces
            .SelectMany(feature =>
                FailingTypes(
                    TypesIn(feature),
                    [.. featureNamespaces.Where(other => other != feature)]
                )
            )
            .ToList();

        Assert.True(
            violations.Count == 0,
            $"Uma feature não pode depender de outra feature (Princípio IV). Tipos que violam a regra:{Environment.NewLine}{string.Join(Environment.NewLine, violations)}"
        );
    }

    [Fact]
    public void Dominio_infra_e_features_nao_dependem_de_setup()
    {
        var result = TypesIn(DomainNamespace, InfraNamespace, FeaturesNamespace)
            .ShouldNot()
            .HaveDependencyOnAny(SetupNamespace)
            .GetResult();

        AssertSuccessful(
            result,
            "Domain/, Infra/ e Features/ não podem depender de Setup/ (Princípio III)"
        );
    }

    [Fact]
    public void Infra_fora_de_data_nao_depende_de_dominio()
    {
        var result = Types
            .InAssembly(ApiAssembly)
            .That()
            .ResideInNamespaceMatching(NamespaceOrChildren(InfraNamespace))
            .And()
            .DoNotResideInNamespaceMatching(NamespaceOrChildren(InfraDataNamespace))
            .ShouldNot()
            .HaveDependencyOnAny(DomainNamespace)
            .GetResult();

        AssertSuccessful(
            result,
            "Infra/, fora de Infra/Data/, não pode depender de Domain/ (Princípio III)"
        );
    }

    private static PredicateList TypesIn(params string[] namespaces) =>
        Types
            .InAssembly(ApiAssembly)
            .That()
            .ResideInNamespaceMatching($"^({string.Join('|', namespaces.Select(Regex))})(\\.|$)");

    private static IEnumerable<string> FailingTypes(
        PredicateList types,
        string[] forbiddenNamespaces
    ) =>
        forbiddenNamespaces.Length == 0
            ? []
            : types
                .ShouldNot()
                .HaveDependencyOnAny(forbiddenNamespaces)
                .GetResult()
                .FailingTypeNames
                ?? [];

    private static string NamespaceOrChildren(string name) => $"^{Regex(name)}(\\.|$)";

    private static string Regex(string name) => System.Text.RegularExpressions.Regex.Escape(name);

    private static List<string> FindFeatureNamespaces() =>
        ApiAssembly
            .GetTypes()
            .Select(type => type.Namespace)
            .OfType<string>()
            .Where(name => name.StartsWith($"{FeaturesNamespace}.", StringComparison.Ordinal))
            .Select(name =>
                $"{FeaturesNamespace}.{name[(FeaturesNamespace.Length + 1)..].Split('.')[0]}"
            )
            .Distinct()
            .Order(StringComparer.Ordinal)
            .ToList();

    private static void AssertSuccessful(TestResult result, string rule)
    {
        var violations = result.FailingTypeNames ?? [];
        Assert.True(
            result.IsSuccessful,
            $"{rule}. Tipos que violam a regra:{Environment.NewLine}{string.Join(Environment.NewLine, violations)}"
        );
    }
}
