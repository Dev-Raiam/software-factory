using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Irrigacao.Api.Domain.Entities.Irrigacao;
using Irrigacao.Api.Features.Irrigacoes.Response;
using Irrigacao.Api.Infra.Results;
using Irrigacao.Api.Infra.Security;
using Irrigacao.Integracao.Tests.Autenticacao;
using Irrigacao.Integracao.Tests.Dados;
using AgregadoIrrigacao = Irrigacao.Api.Domain.Entities.Irrigacao.Irrigacao;

namespace Irrigacao.Integracao.Tests.Irrigacoes;

public sealed class AlterarIdentificacaoTests(BancoMigrado banco)
    : IClassFixture<BancoMigrado>,
        IAsyncLifetime
{
    private static readonly DateTimeOffset Passado = new(2026, 1, 10, 9, 0, 0, TimeSpan.Zero);

    private readonly Guid conta = Guid.NewGuid();
    private IrrigacoesApiFactory factory = null!;

    public Task InitializeAsync()
    {
        factory = new IrrigacoesApiFactory(banco);
        return Task.CompletedTask;
    }

    public async Task DisposeAsync() => await factory.DisposeAsync();

    [Fact]
    public async Task Irrigacao_arquivada_tem_a_identificacao_alterada_e_continua_arquivada()
    {
        var irrigacao = await Incluir(conta, "Pivô antigo", arquivada: true);
        var inicio = DateTimeOffset.UtcNow;

        using var response = await Put(TokenDaConta(conta), irrigacao.IdPublico, "Pivô novo");

        var fim = DateTimeOffset.UtcNow;
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var resumo = (await response.Content.ReadFromJsonAsync<Resumo>())!;
        Assert.Equal("Pivô novo", resumo.Identificacao);
        var gravada = await Gravada(conta, irrigacao.IdPublico);
        Assert.Equal("Pivô novo", gravada.Identificacao.Valor);
        Assert.Equal(EstadoCadastral.Arquivada, gravada.EstadoCadastral);
        Assert.InRange(gravada.UltimaMovimentacao, inicio, fim);
    }

    [Fact]
    public async Task Identificacao_em_uso_por_outra_irrigacao_da_conta_responde_409_sem_alterar_nada()
    {
        await Incluir(conta, "Pivô Norte", arquivada: false);
        var outra = await Incluir(conta, "Gotejo", arquivada: false);

        using var response = await Put(TokenDaConta(conta), outra.IdPublico, "pivo norte");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal(
            ResponseResult.ProblemJsonMediaType,
            response.Content.Headers.ContentType?.MediaType
        );
        var gravada = await Gravada(conta, outra.IdPublico);
        Assert.Equal("Gotejo", gravada.Identificacao.Valor);
        Assert.Equal(Passado, gravada.UltimaMovimentacao);
    }

    [Fact]
    public async Task Mudar_so_maiusculas_ou_acentos_da_propria_identificacao_altera_e_registra_a_movimentacao()
    {
        var irrigacao = await Incluir(conta, "pivo", arquivada: false);

        using var response = await Put(TokenDaConta(conta), irrigacao.IdPublico, "Pivô");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var resumo = (await response.Content.ReadFromJsonAsync<Resumo>())!;
        Assert.Equal("Pivô", resumo.Identificacao);
        var gravada = await Gravada(conta, irrigacao.IdPublico);
        Assert.Equal("Pivô", gravada.Identificacao.Valor);
        Assert.True(gravada.UltimaMovimentacao > Passado);
    }

    [Theory]
    [InlineData("")]
    [InlineData("12345678901234567890123456789012345678901")]
    public async Task Identificacao_vazia_ou_com_mais_de_40_caracteres_responde_400_no_campo_identificacao(
        string identificacao
    )
    {
        var irrigacao = await Incluir(conta, "Pivô válido", arquivada: false);

        using var response = await Put(TokenDaConta(conta), irrigacao.IdPublico, identificacao);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        using var corpo = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(
            ["identificacao"],
            corpo.RootElement.GetProperty("errors").EnumerateObject().Select(erro => erro.Name)
        );
        var gravada = await Gravada(conta, irrigacao.IdPublico);
        Assert.Equal("Pivô válido", gravada.Identificacao.Valor);
        Assert.Equal(Passado, gravada.UltimaMovimentacao);
    }

    [Fact]
    public async Task Irrigacao_de_outra_conta_responde_404_sem_alterar_nada()
    {
        var irrigacao = await Incluir(conta, "Pivô da conta A", arquivada: false);

        using var response = await Put(
            TokenDaConta(Guid.NewGuid()),
            irrigacao.IdPublico,
            "Invadida"
        );

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal(
            ResponseResult.ProblemJsonMediaType,
            response.Content.Headers.ContentType?.MediaType
        );
        var gravada = await Gravada(conta, irrigacao.IdPublico);
        Assert.Equal("Pivô da conta A", gravada.Identificacao.Valor);
        Assert.Equal(Passado, gravada.UltimaMovimentacao);
    }

    [Fact]
    public async Task Mesma_grafia_salva_responde_200_sem_registrar_movimentacao()
    {
        var irrigacao = await Incluir(conta, "Pivô Leste", arquivada: false);

        using var response = await Put(TokenDaConta(conta), irrigacao.IdPublico, " Pivô Leste ");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var gravada = await Gravada(conta, irrigacao.IdPublico);
        Assert.Equal("Pivô Leste", gravada.Identificacao.Valor);
        Assert.Equal(Passado, gravada.UltimaMovimentacao);
    }

    [Fact]
    public async Task Token_sem_a_funcionalidade_de_alterar_identificacao_responde_403()
    {
        var irrigacao = await Incluir(conta, "Pivô sem permissão", arquivada: false);

        using var response = await Put(
            Tokens.Verificado(conta, Funcionalidades.GerenciarIrrigacoes),
            irrigacao.IdPublico,
            "Outro nome"
        );

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        var gravada = await Gravada(conta, irrigacao.IdPublico);
        Assert.Equal("Pivô sem permissão", gravada.Identificacao.Valor);
    }

    private static string TokenDaConta(Guid contaId) =>
        Tokens.Verificado(contaId, Funcionalidades.AlterarIdentificacao);

    private async Task<AgregadoIrrigacao> Incluir(
        Guid contaId,
        string identificacao,
        bool arquivada
    )
    {
        var irrigacao = AgregadoIrrigacao.Criar(Identificacao.Criar(identificacao), Passado);
        if (arquivada)
        {
            irrigacao.Arquivar(Passado);
        }

        await using var contexto = banco.CriarContextoDaConta(contaId);
        contexto.Add(irrigacao);
        await contexto.SaveChangesAsync();
        return irrigacao;
    }

    private async Task<AgregadoIrrigacao> Gravada(Guid contaId, Guid irrigacaoId) =>
        Assert.Single(
            await IrrigacoesNoBanco.DaConta(banco, contaId),
            irrigacao => irrigacao.IdPublico == irrigacaoId
        );

    private async Task<HttpResponseMessage> Put(
        string token,
        Guid irrigacaoId,
        string identificacao
    )
    {
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = Tokens.Bearer(token);
        return await client.PutAsJsonAsync(
            $"/v1/irrigacoes/{irrigacaoId}/identificacao",
            new { identificacao }
        );
    }
}
