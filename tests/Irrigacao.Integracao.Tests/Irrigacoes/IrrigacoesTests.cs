using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Irrigacao.Api.Domain.Entities.Irrigacao;
using Irrigacao.Api.Features.Irrigacoes.Response;
using Irrigacao.Api.Infra.Security;
using Irrigacao.Integracao.Tests.Autenticacao;
using Irrigacao.Integracao.Tests.Dados;
using AgregadoIrrigacao = Irrigacao.Api.Domain.Entities.Irrigacao.Irrigacao;

namespace Irrigacao.Integracao.Tests.Irrigacoes;

public sealed class IrrigacoesTests(BancoDeTestes banco)
    : IClassFixture<BancoDeTestes>,
        IAsyncLifetime
{
    private const string Rota = "/v1/irrigacoes";
    private const string RotaDeExistencia = "/v1/irrigacoes/existencia";

    private static readonly DateTimeOffset T1 = new(2026, 1, 10, 8, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset T2 = T1.AddHours(1);
    private static readonly DateTimeOffset T3 = T1.AddHours(2);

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
    public async Task Existencia_e_falsa_sem_irrigacoes_e_verdadeira_com_so_uma_arquivada()
    {
        var semIrrigacoes = await ObterExistencia(contaA);
        await Incluir(contaB, "Pivô Norte", T1, arquivar: true);
        var comArquivada = await ObterExistencia(contaB);

        Assert.False(semIrrigacoes.Existe);
        Assert.True(comArquivada.Existe);
    }

    [Fact]
    public async Task Agrupamento_ativas_traz_so_as_ativas_e_todas_traz_ambos_os_estados()
    {
        await Incluir(contaA, "Ativa", T1);
        await Incluir(contaA, "Arquivada", T2, arquivar: true);

        var ativas = await Listar(contaA, "agrupamento=ativas");
        var todas = await Listar(contaA, "agrupamento=todas");

        Assert.Equal(["Ativa"], Identificacoes(ativas));
        Assert.Equal("Ativa", ativas[0].EstadoCadastral);
        Assert.Equal(["Arquivada", "Ativa"], Identificacoes(todas));
    }

    [Fact]
    public async Task Recentes_ordena_pela_ultima_movimentacao_mais_recente_e_ignora_a_ordenacao()
    {
        await Incluir(contaA, "B", T1);
        await Incluir(contaA, "A", T2);
        await Incluir(contaA, "C", T3);

        var recentes = await Listar(contaA, "agrupamento=recentes&ordenacao=identificacao-asc");

        Assert.Equal(["C", "A", "B"], Identificacoes(recentes));
    }

    [Fact]
    public async Task Recentes_desempata_movimentacoes_iguais_pela_identificacao()
    {
        await Incluir(contaA, "Zeta", T1);
        await Incluir(contaA, "Alfa", T1);

        var recentes = await Listar(contaA, "agrupamento=recentes");

        Assert.Equal(["Alfa", "Zeta"], Identificacoes(recentes));
    }

    [Theory]
    [InlineData("pivo")]
    [InlineData("NORTE")]
    public async Task Termo_ignora_caixa_e_acentos_e_casa_parte_da_identificacao(string termo)
    {
        await Incluir(contaA, "Pivô Norte", T1);
        await Incluir(contaA, "Gotejo Sul", T2);

        var encontradas = await Listar(contaA, $"termo={termo}");

        Assert.Equal(["Pivô Norte"], Identificacoes(encontradas));
    }

    [Fact]
    public async Task Termo_combina_com_o_agrupamento()
    {
        await Incluir(contaA, "Pivô Norte", T1);
        await Incluir(contaA, "Pivô Sul", T2, arquivar: true);

        var encontradas = await Listar(contaA, "agrupamento=arquivadas&termo=pivo");

        Assert.Equal(["Pivô Sul"], Identificacoes(encontradas));
    }

    [Fact]
    public async Task Irrigacao_de_outra_conta_nao_aparece_na_listagem_nem_na_existencia()
    {
        await Incluir(contaB, "Pivô Norte", T1);

        var todas = await Listar(contaA, "agrupamento=todas");
        var pesquisadas = await Listar(contaA, "termo=pivo");
        var existencia = await ObterExistencia(contaA);

        Assert.Empty(todas);
        Assert.Empty(pesquisadas);
        Assert.False(existencia.Existe);
    }

    [Theory]
    [InlineData(Rota)]
    [InlineData(RotaDeExistencia)]
    public async Task Token_verificado_sem_a_funcionalidade_responde_403(string rota)
    {
        using var client = ClienteCom(
            Tokens.Verificado(contaA, Funcionalidades.AdicionarIrrigacao)
        );

        using var response = await client.GetAsync(rota);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Agrupamento_desconhecido_responde_400_com_a_chave_agrupamento()
    {
        using var client = ClienteDaConta(contaA);

        using var response = await client.GetAsync($"{Rota}?agrupamento=xpto");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        using var corpo = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.True(corpo.RootElement.GetProperty("errors").TryGetProperty("agrupamento", out _));
    }

    private static List<string> Identificacoes(List<Listagem> listagem) =>
        listagem.Select(item => item.Identificacao).ToList();

    private async Task Incluir(
        Guid conta,
        string identificacao,
        DateTimeOffset agora,
        bool arquivar = false
    )
    {
        var irrigacao = AgregadoIrrigacao.Criar(Identificacao.Criar(identificacao), agora);
        if (arquivar)
        {
            irrigacao.Arquivar(agora);
        }

        await using var contexto = banco.CriarContexto(conta);
        contexto.Add(irrigacao);
        await contexto.SaveChangesAsync();
    }

    private async Task<List<Listagem>> Listar(Guid conta, string parametros)
    {
        using var client = ClienteDaConta(conta);
        using var response = await client.GetAsync($"{Rota}?{parametros}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<List<Listagem>>())!;
    }

    private async Task<Existencia> ObterExistencia(Guid conta)
    {
        using var client = ClienteDaConta(conta);
        return (await client.GetFromJsonAsync<Existencia>(RotaDeExistencia))!;
    }

    private HttpClient ClienteDaConta(Guid conta) =>
        ClienteCom(Tokens.Verificado(conta, Funcionalidades.GerenciarIrrigacoes));

    private HttpClient ClienteCom(string token)
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = Tokens.Bearer(token);
        return client;
    }
}
