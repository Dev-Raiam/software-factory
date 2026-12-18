using System.Net;
using Irrigacao.Api.Infra.Integrations;
using Irrigacao.Api.Infra.Integrations.FiltrosRetencao;
using Irrigacao.Api.Infra.Integrations.FiltrosSeguranca;

namespace Irrigacao.Integracao.Tests.Integrations;

public sealed class FiltrosGatewayTests
{
    private static readonly Guid ContaId = Guid.NewGuid();
    private static readonly Guid IrrigacaoId = Guid.NewGuid();

    [Theory]
    [InlineData("""{"possuiVinculos":true}""", VerificacaoVinculos.ComVinculos)]
    [InlineData("""{"possuiVinculos":false}""", VerificacaoVinculos.SemVinculos)]
    public async Task Filtros_de_retencao_mapeiam_vinculos_e_usam_a_propria_url(
        string body,
        VerificacaoVinculos esperada
    )
    {
        var handler = StubHttpMessageHandler.RespondingOk(body);
        using var host = new GatewayHost(handler);

        var verificacao = await host.Gateway<IFiltrosRetencaoGateway>()
            .VerificarVinculosAsync(ContaId, IrrigacaoId, CancellationToken.None);

        Assert.Equal(esperada, verificacao);
        var request = Assert.Single(handler.Requests);
        Assert.Equal(HttpMethod.Get, request.Method);
        Assert.Equal(
            $"{GatewayHost.FiltrosRetencaoBaseUrl}/v1/contas/{ContaId}/irrigacoes/{IrrigacaoId}/vinculos",
            request.Uri.ToString()
        );
        Assert.False(request.HasAuthorizationHeader);
    }

    [Theory]
    [InlineData("""{"possuiVinculos":true}""", VerificacaoVinculos.ComVinculos)]
    [InlineData("""{"possuiVinculos":false}""", VerificacaoVinculos.SemVinculos)]
    public async Task Filtros_de_seguranca_mapeiam_vinculos_e_usam_a_propria_url(
        string body,
        VerificacaoVinculos esperada
    )
    {
        var handler = StubHttpMessageHandler.RespondingOk(body);
        using var host = new GatewayHost(handler);

        var verificacao = await host.Gateway<IFiltrosSegurancaGateway>()
            .VerificarVinculosAsync(ContaId, IrrigacaoId, CancellationToken.None);

        Assert.Equal(esperada, verificacao);
        var request = Assert.Single(handler.Requests);
        Assert.Equal(HttpMethod.Get, request.Method);
        Assert.Equal(
            $"{GatewayHost.FiltrosSegurancaBaseUrl}/v1/contas/{ContaId}/irrigacoes/{IrrigacaoId}/vinculos",
            request.Uri.ToString()
        );
        Assert.False(request.HasAuthorizationHeader);
    }

    [Fact]
    public async Task Filtros_sem_resposta_valida_viram_nao_verificado()
    {
        var handler = StubHttpMessageHandler.Responding((HttpStatusCode.ServiceUnavailable, "{}"));
        using var host = new GatewayHost(handler);

        var retencao = await host.Gateway<IFiltrosRetencaoGateway>()
            .VerificarVinculosAsync(ContaId, IrrigacaoId, CancellationToken.None);
        var seguranca = await host.Gateway<IFiltrosSegurancaGateway>()
            .VerificarVinculosAsync(ContaId, IrrigacaoId, CancellationToken.None);

        Assert.Equal(VerificacaoVinculos.NaoVerificado, retencao);
        Assert.Equal(VerificacaoVinculos.NaoVerificado, seguranca);
    }
}
