using System.Net;
using System.Net.Http.Json;
using Irrigacao.Api.Domain.Entities.Irrigacao;
using Irrigacao.Api.Features.Irrigacoes.Response;
using Irrigacao.Api.Infra.Integrations.Automacao;
using Irrigacao.Api.Infra.Results;
using Irrigacao.Api.Infra.Security;
using Irrigacao.Integracao.Tests.Autenticacao;
using Irrigacao.Integracao.Tests.Dados;
using AgregadoIrrigacao = Irrigacao.Api.Domain.Entities.Irrigacao.Irrigacao;

namespace Irrigacao.Integracao.Tests.Irrigacoes;

public sealed class ObterIrrigacaoTests(BancoDeTestes banco)
    : IClassFixture<BancoDeTestes>,
        IAsyncLifetime
{
    private static readonly DateTimeOffset Agora = new(2026, 12, 18, 12, 0, 0, TimeSpan.Zero);
    private static readonly Acao DisponivelEHabilitada = new(Disponivel: true, Habilitada: true);

    private readonly Guid conta = Guid.NewGuid();
    private IrrigacoesApiFactory factory = null!;

    public Task InitializeAsync()
    {
        factory = new IrrigacoesApiFactory(banco);
        return Task.CompletedTask;
    }

    public async Task DisposeAsync() => await factory.DisposeAsync();

    [Fact]
    public async Task Ativa_com_automacao_nao_credenciada_tem_arquivar_habilitado_e_restaurar_indisponivel()
    {
        var irrigacao = await Incluir(conta, "Pivô central", arquivada: false);
        factory.Automacao.Resultado = ConsultaSituacaoAutomacao.Obtida(
            SituacaoAutomacao.NaoCredenciada
        );

        var detalhes = await ObterComSucesso(conta, irrigacao.IdPublico);

        Assert.Equal(irrigacao.IdPublico, detalhes.Id);
        Assert.Equal("Pivô central", detalhes.Identificacao);
        Assert.Equal("Ativa", detalhes.EstadoCadastral);
        Assert.Equal("NaoCredenciada", detalhes.SituacaoAutomacao);
        Assert.Equal(DisponivelEHabilitada, detalhes.Acoes.AlterarIdentificacao);
        Assert.Equal(DisponivelEHabilitada, detalhes.Acoes.Remover);
        Assert.Equal(DisponivelEHabilitada, detalhes.Acoes.Arquivar);
        Assert.False(detalhes.Acoes.Restaurar.Disponivel);
    }

    [Theory]
    [InlineData(SituacaoAutomacao.Credenciada)]
    [InlineData(SituacaoAutomacao.AguardandoCredenciamento)]
    public async Task Ativa_com_automacao_credenciada_ou_aguardando_tem_arquivar_visivel_e_desabilitado(
        SituacaoAutomacao situacao
    )
    {
        var irrigacao = await Incluir(conta, "Gotejamento", arquivada: false);
        factory.Automacao.Resultado = ConsultaSituacaoAutomacao.Obtida(situacao);

        var detalhes = await ObterComSucesso(conta, irrigacao.IdPublico);

        Assert.Equal(situacao.ToString(), detalhes.SituacaoAutomacao);
        Assert.Equal(new Acao(Disponivel: true, Habilitada: false), detalhes.Acoes.Arquivar);
    }

    [Fact]
    public async Task Ativa_com_automacao_descredenciada_tem_arquivar_habilitado()
    {
        var irrigacao = await Incluir(conta, "Aspersão", arquivada: false);
        factory.Automacao.Resultado = ConsultaSituacaoAutomacao.Obtida(
            SituacaoAutomacao.Descredenciada
        );

        var detalhes = await ObterComSucesso(conta, irrigacao.IdPublico);

        Assert.Equal(DisponivelEHabilitada, detalhes.Acoes.Arquivar);
    }

    [Fact]
    public async Task Automacao_indisponivel_responde_200_com_situacao_indisponivel_e_arquivar_desabilitado()
    {
        var irrigacao = await Incluir(conta, "Microaspersão", arquivada: false);
        factory.Automacao.Resultado = ConsultaSituacaoAutomacao.Indisponivel;

        var detalhes = await ObterComSucesso(conta, irrigacao.IdPublico);

        Assert.Equal("Indisponivel", detalhes.SituacaoAutomacao);
        Assert.True(detalhes.Acoes.Arquivar.Disponivel);
        Assert.False(detalhes.Acoes.Arquivar.Habilitada);
    }

    [Fact]
    public async Task Arquivada_tem_restaurar_habilitado_e_arquivar_indisponivel()
    {
        var irrigacao = await Incluir(conta, "Pivô arquivado", arquivada: true);
        factory.Automacao.Resultado = ConsultaSituacaoAutomacao.Obtida(
            SituacaoAutomacao.NaoCredenciada
        );

        var detalhes = await ObterComSucesso(conta, irrigacao.IdPublico);

        Assert.Equal(irrigacao.IdPublico, detalhes.Id);
        Assert.Equal("Pivô arquivado", detalhes.Identificacao);
        Assert.Equal("Arquivada", detalhes.EstadoCadastral);
        Assert.Equal(DisponivelEHabilitada, detalhes.Acoes.AlterarIdentificacao);
        Assert.Equal(DisponivelEHabilitada, detalhes.Acoes.Remover);
        Assert.Equal(DisponivelEHabilitada, detalhes.Acoes.Restaurar);
        Assert.False(detalhes.Acoes.Arquivar.Disponivel);
        Assert.False(detalhes.Acoes.Arquivar.Habilitada);
    }

    [Fact]
    public async Task Irrigacao_de_outra_conta_responde_404_em_problem_json()
    {
        var irrigacao = await Incluir(conta, "Pivô da conta A", arquivada: false);

        var resposta = await Obter(
            Tokens.Verificado(Guid.NewGuid(), Funcionalidades.DetalhesIrrigacao),
            irrigacao.IdPublico
        );

        Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);
        Assert.Equal(
            ResponseResult.ProblemJsonMediaType,
            resposta.Content.Headers.ContentType?.MediaType
        );
    }

    [Fact]
    public async Task Token_sem_a_permissao_de_detalhes_responde_403()
    {
        var irrigacao = await Incluir(conta, "Pivô sem permissão", arquivada: false);

        var resposta = await Obter(
            Tokens.Verificado(conta, Funcionalidades.GerenciarIrrigacoes),
            irrigacao.IdPublico
        );

        Assert.Equal(HttpStatusCode.Forbidden, resposta.StatusCode);
    }

    private async Task<AgregadoIrrigacao> Incluir(
        Guid contaId,
        string identificacao,
        bool arquivada
    )
    {
        var irrigacao = AgregadoIrrigacao.Criar(Identificacao.Criar(identificacao), Agora);
        if (arquivada)
        {
            irrigacao.Arquivar(Agora);
        }

        await using var contexto = banco.CriarContexto(contaId);
        contexto.Add(irrigacao);
        await contexto.SaveChangesAsync();
        return irrigacao;
    }

    private async Task<Detalhes> ObterComSucesso(Guid contaId, Guid irrigacaoId)
    {
        var resposta = await Obter(
            Tokens.Verificado(contaId, Funcionalidades.DetalhesIrrigacao),
            irrigacaoId
        );

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        return (await resposta.Content.ReadFromJsonAsync<Detalhes>())!;
    }

    private async Task<HttpResponseMessage> Obter(string token, Guid irrigacaoId)
    {
        var cliente = factory.CreateClient();
        cliente.DefaultRequestHeaders.Authorization = Tokens.Bearer(token);
        return await cliente.GetAsync($"/v1/irrigacoes/{irrigacaoId}");
    }
}
