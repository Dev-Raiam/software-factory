using Irrigacao.Api.Infra.Integrations.Automacao;

namespace Irrigacao.Integracao.Tests.Integrations;

public sealed class AutomacaoGatewayTests
{
    private static readonly Guid ContaId = Guid.NewGuid();
    private static readonly Guid IrrigacaoId = Guid.NewGuid();

    [Fact]
    public async Task Situacao_credenciada_recebida_da_automacao_vira_credenciada()
    {
        var handler = StubHttpMessageHandler.RespondingOk("""{"situacao":"Credenciada"}""");
        using var host = new GatewayHost(handler);

        var consulta = await host.Gateway<IAutomacaoGateway>()
            .ObterSituacaoAsync(ContaId, IrrigacaoId, CancellationToken.None);

        Assert.True(consulta.Disponivel);
        Assert.Equal(SituacaoAutomacao.Credenciada, consulta.Situacao);
    }

    [Fact]
    public async Task Requisicao_leva_a_conta_na_rota_e_nenhum_cabecalho_de_autorizacao()
    {
        var handler = StubHttpMessageHandler.RespondingOk("""{"situacao":"Credenciada"}""");
        using var host = new GatewayHost(handler);

        await host.Gateway<IAutomacaoGateway>()
            .ObterSituacaoAsync(ContaId, IrrigacaoId, CancellationToken.None);

        var request = Assert.Single(handler.Requests);
        Assert.Equal(HttpMethod.Get, request.Method);
        Assert.Equal(
            $"{GatewayHost.AutomacaoBaseUrl}/v1/contas/{ContaId}/irrigacoes/{IrrigacaoId}/situacao-automacao",
            request.Uri.ToString()
        );
        Assert.Contains(ContaId.ToString(), request.Uri.AbsolutePath);
        Assert.False(request.HasAuthorizationHeader);
    }

    [Theory]
    [InlineData("NaoCredenciada", SituacaoAutomacao.NaoCredenciada)]
    [InlineData("AguardandoCredenciamento", SituacaoAutomacao.AguardandoCredenciamento)]
    [InlineData("Credenciada", SituacaoAutomacao.Credenciada)]
    [InlineData("Descredenciada", SituacaoAutomacao.Descredenciada)]
    public async Task Cada_situacao_do_contrato_vira_o_seu_estado(
        string recebida,
        SituacaoAutomacao esperada
    )
    {
        var handler = StubHttpMessageHandler.RespondingOk($$"""{"situacao":"{{recebida}}"}""");
        using var host = new GatewayHost(handler);

        var consulta = await host.Gateway<IAutomacaoGateway>()
            .ObterSituacaoAsync(ContaId, IrrigacaoId, CancellationToken.None);

        Assert.Equal(esperada, consulta.Situacao);
    }

    [Theory]
    [InlineData("""{"situacao":"Suspensa"}""")]
    [InlineData("""{"situacao":"credenciada"}""")]
    [InlineData("""{"situacao":""}""")]
    [InlineData("""{"situacao":null}""")]
    [InlineData("""{}""")]
    [InlineData("""{"situacao":2}""")]
    [InlineData("""{"situacao":""")]
    [InlineData("")]
    [InlineData("null")]
    public async Task Situacao_desconhecida_ou_ausente_vira_indisponivel_e_nunca_um_estado(
        string body
    )
    {
        var handler = StubHttpMessageHandler.RespondingOk(body);
        using var host = new GatewayHost(handler);

        var consulta = await host.Gateway<IAutomacaoGateway>()
            .ObterSituacaoAsync(ContaId, IrrigacaoId, CancellationToken.None);

        Assert.Same(ConsultaSituacaoAutomacao.Indisponivel, consulta);
        Assert.False(consulta.Disponivel);
        Assert.Null(consulta.Situacao);
    }

    [Fact]
    public void Situacao_da_automacao_tem_somente_os_quatro_estados_do_dominio()
    {
        Assert.Equal(
            ["NaoCredenciada", "AguardandoCredenciamento", "Credenciada", "Descredenciada"],
            Enum.GetNames<SituacaoAutomacao>()
        );
    }
}
