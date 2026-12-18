using System.Reflection;
using Irrigacao.Api.Setup;

namespace Irrigacao.Arquitetura.Tests;

public sealed class ApiFeatureStructureTests
{
    private static readonly Assembly ApiAssembly = typeof(ApiConfig).Assembly;

    [Fact]
    public void Api_nao_tem_classe_agregadora_de_handlers()
    {
        var violations = HandlerAggregationDetector.FindViolations(ApiAssembly.GetTypes());

        Assert.True(
            violations.Count == 0,
            $"Cada caso de uso tem o seu Handler aninhado; classes agregadoras são proibidas (Princípio III):{Environment.NewLine}{string.Join(Environment.NewLine, violations)}"
        );
    }

    [Fact]
    public void Api_declara_modelos_de_resposta_so_em_response()
    {
        var violations = ResponseModelLocationDetector.FindViolations(ApiAssembly.GetTypes());

        Assert.True(
            violations.Count == 0,
            $"Modelos de resposta ficam em Response/ (Princípios III e IV):{Environment.NewLine}{string.Join(Environment.NewLine, violations)}"
        );
    }

    [Fact]
    public void Controller_nao_usa_o_contexto_de_dados()
    {
        var violations = ControllerDataAccessDetector.FindViolations(ApiAssembly.GetTypes());

        Assert.True(
            violations.Count == 0,
            $"Controllers não acessam o contexto de dados nem o IUnitOfWork (Princípio III):{Environment.NewLine}{string.Join(Environment.NewLine, violations)}"
        );
    }

    [Fact]
    public void Toda_acao_de_controller_declara_uma_politica()
    {
        var violations = ControllerAuthorizationDetector.FindViolations(ApiAssembly.GetTypes());

        Assert.True(
            violations.Count == 0,
            $"Toda ação declara [Authorize(Policy = ...)] de uma funcionalidade ou [AllowAnonymous] (Princípio VI):{Environment.NewLine}{string.Join(Environment.NewLine, violations)}"
        );
    }
}
