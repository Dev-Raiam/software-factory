using System.Diagnostics;
using System.Net;
using System.Net.Http.Headers;
using Irrigacao.Api.Infra.Integrations.Automacao;

namespace Irrigacao.Integracao.Tests.Integrations;

public sealed class IntegrationResilienceTests
{
    private const string CredenciadaBody = """{"situacao":"Credenciada"}""";

    private static readonly Guid ContaId = Guid.NewGuid();
    private static readonly Guid IrrigacaoId = Guid.NewGuid();

    [Fact]
    public async Task Automacao_sem_resposta_vira_indisponivel_dentro_do_tempo_total()
    {
        var handler = StubHttpMessageHandler.NeverAnswering();
        using var host = new GatewayHost(
            handler,
            new Dictionary<string, string?>
            {
                ["Integrations:Automacao:TotalTimeout"] = "00:00:00.300",
            }
        );
        var stopwatch = Stopwatch.StartNew();

        var consulta = await host.Gateway<IAutomacaoGateway>()
            .ObterSituacaoAsync(ContaId, IrrigacaoId, CancellationToken.None);

        stopwatch.Stop();
        Assert.Same(ConsultaSituacaoAutomacao.Indisponivel, consulta);
        Assert.True(
            stopwatch.Elapsed < TimeSpan.FromSeconds(2),
            $"Levou {stopwatch.Elapsed.TotalMilliseconds} ms"
        );
    }

    [Fact]
    public async Task Tempo_esgotado_numa_tentativa_e_retentado()
    {
        var handler = new StubHttpMessageHandler(
            async (attempt, cancellationToken) =>
            {
                if (attempt == 0)
                {
                    await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);
                }

                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(CredenciadaBody),
                };
            }
        );
        using var host = new GatewayHost(
            handler,
            new Dictionary<string, string?>
            {
                ["Integrations:Automacao:AttemptTimeout"] = "00:00:00.100",
            }
        );

        var consulta = await host.Gateway<IAutomacaoGateway>()
            .ObterSituacaoAsync(ContaId, IrrigacaoId, CancellationToken.None);

        Assert.Equal(SituacaoAutomacao.Credenciada, consulta.Situacao);
        Assert.Equal(2, handler.Requests.Count);
    }

    [Fact]
    public async Task Erro_503_seguido_de_200_e_retentado_e_devolve_o_resultado_do_200()
    {
        var handler = StubHttpMessageHandler.Responding(
            (HttpStatusCode.ServiceUnavailable, "{}"),
            (HttpStatusCode.OK, CredenciadaBody)
        );
        using var host = new GatewayHost(handler);

        var consulta = await host.Gateway<IAutomacaoGateway>()
            .ObterSituacaoAsync(ContaId, IrrigacaoId, CancellationToken.None);

        Assert.Equal(SituacaoAutomacao.Credenciada, consulta.Situacao);
        Assert.Equal(2, handler.Requests.Count);
    }

    [Theory]
    [InlineData(HttpStatusCode.RequestTimeout)]
    [InlineData(HttpStatusCode.TooManyRequests)]
    [InlineData(HttpStatusCode.InternalServerError)]
    [InlineData(HttpStatusCode.BadGateway)]
    public async Task Erro_transitorio_e_retentado(HttpStatusCode status)
    {
        var handler = StubHttpMessageHandler.Responding(
            (status, "{}"),
            (HttpStatusCode.OK, CredenciadaBody)
        );
        using var host = new GatewayHost(handler);

        var consulta = await host.Gateway<IAutomacaoGateway>()
            .ObterSituacaoAsync(ContaId, IrrigacaoId, CancellationToken.None);

        Assert.Equal(SituacaoAutomacao.Credenciada, consulta.Situacao);
        Assert.Equal(2, handler.Requests.Count);
    }

    [Theory]
    [InlineData(HttpStatusCode.NotFound)]
    [InlineData(HttpStatusCode.BadRequest)]
    [InlineData(HttpStatusCode.Unauthorized)]
    public async Task Erro_4xx_nao_transitorio_nao_e_retentado_e_vira_indisponivel(
        HttpStatusCode status
    )
    {
        var handler = StubHttpMessageHandler.Responding(
            (status, "{}"),
            (HttpStatusCode.OK, CredenciadaBody)
        );
        using var host = new GatewayHost(handler);

        var consulta = await host.Gateway<IAutomacaoGateway>()
            .ObterSituacaoAsync(ContaId, IrrigacaoId, CancellationToken.None);

        Assert.Same(ConsultaSituacaoAutomacao.Indisponivel, consulta);
        Assert.Single(handler.Requests);
    }

    [Fact]
    public async Task Erro_500_persistente_esgota_as_retentativas_e_vira_indisponivel()
    {
        var handler = StubHttpMessageHandler.Responding((HttpStatusCode.InternalServerError, "{}"));
        using var host = new GatewayHost(handler);

        var consulta = await host.Gateway<IAutomacaoGateway>()
            .ObterSituacaoAsync(ContaId, IrrigacaoId, CancellationToken.None);

        Assert.Same(ConsultaSituacaoAutomacao.Indisponivel, consulta);
        Assert.Equal(3, handler.Requests.Count);
    }

    [Fact]
    public async Task Sem_retentativas_configuradas_faz_uma_so_requisicao()
    {
        var handler = StubHttpMessageHandler.Responding(
            (HttpStatusCode.ServiceUnavailable, "{}"),
            (HttpStatusCode.OK, CredenciadaBody)
        );
        using var host = new GatewayHost(
            handler,
            new Dictionary<string, string?> { ["Integrations:Automacao:MaxRetryAttempts"] = "0" }
        );

        var consulta = await host.Gateway<IAutomacaoGateway>()
            .ObterSituacaoAsync(ContaId, IrrigacaoId, CancellationToken.None);

        Assert.Same(ConsultaSituacaoAutomacao.Indisponivel, consulta);
        Assert.Single(handler.Requests);
    }

    [Theory]
    [InlineData("application/json; charset=charset-inexistente")]
    [InlineData("application/json; charset=utf-7")]
    public async Task Charset_invalido_na_resposta_vira_indisponivel_sem_excecao(string contentType)
    {
        var handler = new StubHttpMessageHandler(
            (_, _) =>
            {
                var content = new StringContent(CredenciadaBody);
                content.Headers.ContentType = MediaTypeHeaderValue.Parse(contentType);
                return Task.FromResult(
                    new HttpResponseMessage(HttpStatusCode.OK) { Content = content }
                );
            }
        );
        using var host = new GatewayHost(handler);

        var consulta = await host.Gateway<IAutomacaoGateway>()
            .ObterSituacaoAsync(ContaId, IrrigacaoId, CancellationToken.None);

        Assert.Same(ConsultaSituacaoAutomacao.Indisponivel, consulta);
        Assert.Single(handler.Requests);
    }

    [Fact]
    public async Task Falha_de_rede_e_retentada_e_vira_indisponivel_sem_excecao()
    {
        var handler = new StubHttpMessageHandler(
            (_, _) => throw new HttpRequestException("conexão recusada")
        );
        using var host = new GatewayHost(handler);

        var consulta = await host.Gateway<IAutomacaoGateway>()
            .ObterSituacaoAsync(ContaId, IrrigacaoId, CancellationToken.None);

        Assert.Same(ConsultaSituacaoAutomacao.Indisponivel, consulta);
        Assert.Equal(3, handler.Requests.Count);
    }

    [Fact]
    public async Task Cancelamento_pelo_chamador_propaga_e_nao_vira_indisponivel()
    {
        var handler = StubHttpMessageHandler.NeverAnswering();
        using var host = new GatewayHost(handler);
        using var cancellation = new CancellationTokenSource(TimeSpan.FromMilliseconds(100));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            host.Gateway<IAutomacaoGateway>()
                .ObterSituacaoAsync(ContaId, IrrigacaoId, cancellation.Token)
        );
        Assert.Single(handler.Requests);
    }
}
