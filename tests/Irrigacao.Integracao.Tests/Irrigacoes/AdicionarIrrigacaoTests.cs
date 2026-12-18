using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Irrigacao.Api.Domain.Entities.Irrigacao;
using Irrigacao.Api.Domain.Events;
using Irrigacao.Api.Features.Irrigacoes.Response;
using Irrigacao.Api.Infra.Results;
using Irrigacao.Api.Infra.Security;
using Irrigacao.Integracao.Tests.Autenticacao;
using Irrigacao.Integracao.Tests.Dados;
using AgregadoIrrigacao = Irrigacao.Api.Domain.Entities.Irrigacao.Irrigacao;

namespace Irrigacao.Integracao.Tests.Irrigacoes;

public sealed class AdicionarIrrigacaoTests(BancoMigrado banco)
    : IClassFixture<BancoMigrado>,
        IAsyncLifetime
{
    private const string Rota = "/v1/irrigacoes";

    private readonly Guid contaA = Guid.NewGuid();
    private readonly Guid contaB = Guid.NewGuid();
    private IrrigacoesApiFactory factory = null!;

    public Task InitializeAsync()
    {
        factory = new IrrigacoesApiFactory(banco);
        return Task.CompletedTask;
    }

    public async Task DisposeAsync() => await factory.DisposeAsync();

    [Fact]
    public async Task Inclusao_grava_irrigacao_ativa_na_conta_e_solicita_so_as_criacoes_com_quantidade_maior_que_zero()
    {
        var outboxAntes = await IrrigacoesNoBanco.MensagensNoOutbox(banco);
        var inicio = DateTimeOffset.UtcNow;

        using var response = await Post(
            TokenDaConta(contaA),
            new
            {
                identificacao = "Pivô Norte",
                quantidadeSetores = 3,
                quantidadeFiltrosRetencao = 2,
                quantidadeFiltrosSeguranca = 0,
            }
        );

        var fim = DateTimeOffset.UtcNow;
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var resumo = (await response.Content.ReadFromJsonAsync<Resumo>())!;
        Assert.EndsWith($"/v1/irrigacoes/{resumo.Id}", response.Headers.Location!.ToString());

        var gravada = Assert.Single(await IrrigacoesNoBanco.DaConta(banco, contaA));
        Assert.Equal(resumo.Id, gravada.IdPublico);
        Assert.Equal(EstadoCadastral.Ativa, gravada.EstadoCadastral);
        Assert.Equal(TimeSpan.Zero, gravada.UltimaMovimentacao.Offset);
        Assert.InRange(gravada.UltimaMovimentacao, inicio, fim);

        Assert.Equal(outboxAntes + 2, await IrrigacoesNoBanco.MensagensNoOutbox(banco));
        var eventos = await IrrigacoesNoBanco.EventosDaIrrigacao(banco, resumo.Id);
        Assert.Equal(
            [
                (SolicitacaoCriacaoFiltrosRetencao.NomeDoContrato, 2),
                (SolicitacaoCriacaoSetores.NomeDoContrato, 3),
            ],
            eventos
                .Select(evento => (evento.Tipo, evento.Payload["quantidade"]!.GetValue<int>()))
                .OrderBy(evento => evento.Tipo, StringComparer.Ordinal)
        );
        Assert.All(
            eventos,
            evento =>
            {
                Assert.Equal(
                    resumo.Id,
                    Guid.Parse(evento.Payload["irrigacaoId"]!.GetValue<string>())
                );
                Assert.Equal(contaA, Guid.Parse(evento.Payload["contaId"]!.GetValue<string>()));
            }
        );
        Assert.DoesNotContain(
            eventos,
            evento => evento.Tipo == SolicitacaoCriacaoFiltrosSeguranca.NomeDoContrato
        );
    }

    [Fact]
    public async Task Quantidades_nao_informadas_usam_um_setor_um_filtro_de_retencao_e_nenhum_de_seguranca()
    {
        var outboxAntes = await IrrigacoesNoBanco.MensagensNoOutbox(banco);

        using var response = await Post(TokenDaConta(contaA), new { identificacao = "Gotejo" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var resumo = (await response.Content.ReadFromJsonAsync<Resumo>())!;
        Assert.Equal(outboxAntes + 2, await IrrigacoesNoBanco.MensagensNoOutbox(banco));
        var eventos = await IrrigacoesNoBanco.EventosDaIrrigacao(banco, resumo.Id);
        Assert.Equal(
            [
                (SolicitacaoCriacaoFiltrosRetencao.NomeDoContrato, 1),
                (SolicitacaoCriacaoSetores.NomeDoContrato, 1),
            ],
            eventos
                .Select(evento => (evento.Tipo, evento.Payload["quantidade"]!.GetValue<int>()))
                .OrderBy(evento => evento.Tipo, StringComparer.Ordinal)
        );
    }

    [Theory]
    [InlineData("quantidadeFiltrosSeguranca", 11)]
    [InlineData("quantidadeFiltrosRetencao", 0)]
    [InlineData("quantidadeSetores", 100)]
    public async Task Quantidade_fora_do_limite_responde_400_no_campo_e_nao_grava_nada(
        string campo,
        int quantidade
    )
    {
        var outboxAntes = await IrrigacoesNoBanco.MensagensNoOutbox(banco);

        using var response = await Post(
            TokenDaConta(contaA),
            new Dictionary<string, object>
            {
                ["identificacao"] = "Fora do limite",
                [campo] = quantidade,
            }
        );

        await AssertErroNoCampo(response, campo);
        Assert.Empty(await IrrigacoesNoBanco.DaConta(banco, contaA));
        Assert.Equal(outboxAntes, await IrrigacoesNoBanco.MensagensNoOutbox(banco));
    }

    [Fact]
    public async Task Identificacao_vazia_responde_400_no_campo_identificacao()
    {
        using var response = await Post(TokenDaConta(contaA), new { identificacao = "" });

        await AssertErroNoCampo(response, "identificacao");
        Assert.Empty(await IrrigacoesNoBanco.DaConta(banco, contaA));
    }

    [Fact]
    public async Task Identificacao_em_uso_na_conta_por_irrigacao_arquivada_responde_409_sem_gravar_nada()
    {
        await IncluirArquivada(contaA, "PIVÔ CENTRAL");
        var outboxAntes = await IrrigacoesNoBanco.MensagensNoOutbox(banco);

        using var response = await Post(
            TokenDaConta(contaA),
            new { identificacao = "Pivo Central" }
        );

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal(
            ResponseResult.ProblemJsonMediaType,
            response.Content.Headers.ContentType?.MediaType
        );
        Assert.Equal(outboxAntes, await IrrigacoesNoBanco.MensagensNoOutbox(banco));
        Assert.Single(await IrrigacoesNoBanco.DaConta(banco, contaA));
    }

    [Fact]
    public async Task Identificacao_em_uso_em_outra_conta_nao_impede_a_inclusao()
    {
        await IncluirArquivada(contaA, "PIVÔ CENTRAL");

        using var response = await Post(
            TokenDaConta(contaB),
            new { identificacao = "Pivo Central" }
        );

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Single(await IrrigacoesNoBanco.DaConta(banco, contaB));
    }

    [Fact]
    public async Task Conta_do_corpo_e_ignorada_e_irrigacao_e_eventos_ficam_na_conta_do_token()
    {
        using var response = await Post(
            TokenDaConta(contaA),
            new { identificacao = "Aspersor", contaId = contaB }
        );

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var resumo = (await response.Content.ReadFromJsonAsync<Resumo>())!;
        var gravada = Assert.Single(await IrrigacoesNoBanco.DaConta(banco, contaA));
        Assert.Equal(resumo.Id, gravada.IdPublico);
        Assert.Equal(contaA, gravada.ContaId);
        Assert.Empty(await IrrigacoesNoBanco.DaConta(banco, contaB));
        var eventos = await IrrigacoesNoBanco.EventosDaIrrigacao(banco, resumo.Id);
        Assert.NotEmpty(eventos);
        Assert.All(
            eventos,
            evento =>
                Assert.Equal(contaA, Guid.Parse(evento.Payload["contaId"]!.GetValue<string>()))
        );
    }

    [Fact]
    public async Task Sem_token_responde_401_e_nao_grava_nada()
    {
        var outboxAntes = await IrrigacoesNoBanco.MensagensNoOutbox(banco);
        using var client = factory.CreateClient();

        using var response = await client.PostAsJsonAsync(
            Rota,
            new { identificacao = "Sem token" }
        );

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal(outboxAntes, await IrrigacoesNoBanco.MensagensNoOutbox(banco));
    }

    [Fact]
    public async Task Token_sem_a_funcionalidade_de_adicionar_responde_403_e_nao_grava_nada()
    {
        var outboxAntes = await IrrigacoesNoBanco.MensagensNoOutbox(banco);

        using var response = await Post(
            Tokens.Verificado(contaA, Funcionalidades.GerenciarIrrigacoes),
            new { identificacao = "Sem permissão" }
        );

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Empty(await IrrigacoesNoBanco.DaConta(banco, contaA));
        Assert.Equal(outboxAntes, await IrrigacoesNoBanco.MensagensNoOutbox(banco));
    }

    private static string TokenDaConta(Guid conta) =>
        Tokens.Verificado(conta, Funcionalidades.AdicionarIrrigacao);

    private static async Task AssertErroNoCampo(HttpResponseMessage response, string campo)
    {
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(
            ResponseResult.ProblemJsonMediaType,
            response.Content.Headers.ContentType?.MediaType
        );
        using var corpo = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var campos = corpo
            .RootElement.GetProperty("errors")
            .EnumerateObject()
            .Select(erro => erro.Name);
        Assert.Equal([campo], campos);
    }

    private async Task IncluirArquivada(Guid conta, string identificacao)
    {
        await using var contexto = banco.CriarContextoDaConta(conta);
        var irrigacao = AgregadoIrrigacao.Criar(
            Identificacao.Criar(identificacao),
            DateTimeOffset.UtcNow
        );
        contexto.Add(irrigacao);
        await contexto.SaveChangesAsync();
        irrigacao.Arquivar(DateTimeOffset.UtcNow);
        await contexto.SaveChangesAsync();
    }

    private async Task<HttpResponseMessage> Post(string token, object corpo)
    {
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = Tokens.Bearer(token);
        return await client.PostAsJsonAsync(Rota, corpo);
    }
}
