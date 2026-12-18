using System.Net;
using System.Net.Http.Json;
using Irrigacao.Api.Infra.Security;
using Irrigacao.Integracao.Tests.Dados;
using Irrigacao.Integracao.Tests.Features.RegistroDeAmostra.Response;
using Microsoft.EntityFrameworkCore;

namespace Irrigacao.Integracao.Tests.Autenticacao;

public sealed class IsolamentoPorContaTests(BancoDeTestes banco)
    : IClassFixture<BancoDeTestes>,
        IAsyncLifetime
{
    private const string Rota = "/v1/registros-de-amostra";

    private readonly Guid contaA = Guid.NewGuid();
    private readonly Guid contaB = Guid.NewGuid();
    private RegistroDeAmostraApiFactory factory = null!;

    public Task InitializeAsync()
    {
        factory = new RegistroDeAmostraApiFactory(banco);
        return Task.CompletedTask;
    }

    public async Task DisposeAsync() => await factory.DisposeAsync();

    [Fact]
    public async Task Registro_da_conta_a_nao_aparece_para_a_conta_b()
    {
        var registroDeA = await Adicionar(TokenDaConta(contaA), new { nome = "Registro de A" });

        var vistosPorB = await Obter(TokenDaConta(contaB), Rota);
        var vistosPorA = await Obter(TokenDaConta(contaA), Rota);

        Assert.DoesNotContain(vistosPorB, registro => registro.Id == registroDeA.Id);
        Assert.Contains(vistosPorA, registro => registro.Id == registroDeA.Id);
    }

    [Fact]
    public async Task Conta_do_corpo_e_ignorada_e_o_registro_fica_na_conta_do_token()
    {
        var registro = await Adicionar(
            TokenDaConta(contaA),
            new { nome = "Tentativa na conta B", contaId = contaB }
        );

        await using var contextoDeA = banco.CriarContexto(contaA);
        var gravado = await contextoDeA
            .Set<RegistroDeAmostra>()
            .AsNoTracking()
            .SingleAsync(r => r.Id == registro.Id);
        Assert.Equal(contaA, gravado.ContaId);
    }

    [Fact]
    public async Task Conta_da_query_string_e_ignorada_e_a_consulta_usa_a_conta_do_token()
    {
        var registroDeA = await Adicionar(TokenDaConta(contaA), new { nome = "Registro de A" });
        var registroDeB = await Adicionar(TokenDaConta(contaB), new { nome = "Registro de B" });

        var vistos = await Obter(TokenDaConta(contaA), $"{Rota}?contaId={contaB}");

        Assert.Contains(vistos, registro => registro.Id == registroDeA.Id);
        Assert.DoesNotContain(vistos, registro => registro.Id == registroDeB.Id);
        Assert.All(vistos, registro => Assert.Equal(contaA, registro.ContaId));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("nao-e-um-guid")]
    public async Task Token_sem_conta_valida_recebe_lista_vazia(string? conta)
    {
        await Adicionar(TokenDaConta(contaA), new { nome = "Registro de A" });

        var vistos = await Obter(
            Tokens.Emitir(true, conta, Funcionalidades.GerenciarIrrigacoes),
            Rota
        );

        Assert.Empty(vistos);
    }

    private static string TokenDaConta(Guid conta) =>
        Tokens.Verificado(conta, Funcionalidades.GerenciarIrrigacoes);

    private async Task<Resumo> Adicionar(string token, object corpo)
    {
        using var client = ClienteCom(token);
        using var response = await client.PostAsJsonAsync(Rota, corpo);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<Resumo>())!;
    }

    private async Task<List<Resumo>> Obter(string token, string rota)
    {
        using var client = ClienteCom(token);
        return (await client.GetFromJsonAsync<List<Resumo>>(rota))!;
    }

    private HttpClient ClienteCom(string token)
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = Tokens.Bearer(token);
        return client;
    }
}
