using System.Net;
using System.Net.Http.Json;
using Irrigacao.Api.Infra.Results;
using Irrigacao.Api.Infra.Security;
using Irrigacao.Integracao.Tests.Autenticacao;
using Irrigacao.Integracao.Tests.Dados;
using Microsoft.EntityFrameworkCore;

namespace Irrigacao.Integracao.Tests.Irrigacoes;

public sealed class AdicionarIrrigacaoFalhaNoOutboxTests(BancoMigrado banco)
    : IClassFixture<BancoMigrado>,
        IAsyncLifetime
{
    private const string Rota = "/v1/irrigacoes";
    private const string GatilhoDeFalha = "dbo.TR_OutboxMessages_FalhaForcada";

    private readonly Guid conta = Guid.NewGuid();
    private IrrigacoesApiFactory factory = null!;

    public Task InitializeAsync()
    {
        factory = new IrrigacoesApiFactory(banco);
        return Task.CompletedTask;
    }

    public async Task DisposeAsync() => await factory.DisposeAsync();

    [Fact]
    public async Task Falha_ao_gravar_o_outbox_desfaz_a_irrigacao_e_a_nova_tentativa_grava_uma_so()
    {
        var corpo = new { identificacao = "Pivô Leste", quantidadeFiltrosSeguranca = 2 };
        var outboxAntes = await IrrigacoesNoBanco.MensagensNoOutbox(banco);
        await ExecutarNoBanco(
            $"CREATE TRIGGER {GatilhoDeFalha} ON dbo.OutboxMessages AFTER INSERT AS THROW 50000, 'Falha forçada do Outbox.', 1;"
        );

        using (var falha = await Post(corpo))
        {
            Assert.Equal(HttpStatusCode.InternalServerError, falha.StatusCode);
            Assert.Equal(
                ResponseResult.ProblemJsonMediaType,
                falha.Content.Headers.ContentType?.MediaType
            );
        }

        Assert.Empty(await IrrigacoesNoBanco.DaConta(banco, conta));
        Assert.Equal(outboxAntes, await IrrigacoesNoBanco.MensagensNoOutbox(banco));

        await ExecutarNoBanco($"DROP TRIGGER {GatilhoDeFalha};");

        using var novaTentativa = await Post(corpo);
        Assert.Equal(HttpStatusCode.Created, novaTentativa.StatusCode);
        var gravada = Assert.Single(await IrrigacoesNoBanco.DaConta(banco, conta));
        Assert.Equal("Pivô Leste", gravada.Identificacao.Valor);
    }

    private async Task ExecutarNoBanco(string comando)
    {
        await using var contexto = banco.CriarContextoDoServico();
        await contexto.Database.ExecuteSqlRawAsync(comando);
    }

    private async Task<HttpResponseMessage> Post(object corpo)
    {
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = Tokens.Bearer(
            Tokens.Verificado(conta, Funcionalidades.AdicionarIrrigacao)
        );
        return await client.PostAsJsonAsync(Rota, corpo);
    }
}
