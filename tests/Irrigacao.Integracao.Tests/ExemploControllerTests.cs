using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Irrigacao.Api.Infra.Security;
using Irrigacao.Integracao.Tests.Autenticacao;
using Irrigacao.Integracao.Tests.Features.Exemplo;
using Irrigacao.Integracao.Tests.Features.Exemplo.Response;

namespace Irrigacao.Integracao.Tests;

public sealed class ExemploControllerTests : IAsyncLifetime
{
    private const string Rota = "/v1/exemplos";
    private const string ProblemJsonMediaType = "application/problem+json";

    private readonly ExemploApiFactory factory = new();
    private HttpClient client = null!;

    public Task InitializeAsync()
    {
        client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = Tokens.Bearer(
            Tokens.Verificado(Guid.NewGuid(), Funcionalidades.GerenciarIrrigacoes)
        );
        return Task.CompletedTask;
    }

    public async Task DisposeAsync()
    {
        client.Dispose();
        await factory.DisposeAsync();
    }

    public static TheoryData<string> CorposComNomeInvalido =>
        new()
        {
            "{}",
            $$"""{"nome":"{{new string('a', AdicionarExemplo.NomeTamanhoMaximo + 1)}}"}""",
        };

    [Theory]
    [MemberData(nameof(CorposComNomeInvalido))]
    public async Task Nome_invalido_responde_400_com_erro_em_nome_sem_chamar_o_handler(string corpo)
    {
        using var response = await PostJson(corpo);

        await AssertErroDeValidacaoEmNome(response);
        Assert.Equal(0, factory.Store.Count);
    }

    [Fact]
    public async Task Falha_em_validate_responde_400_em_nome_sem_chamar_o_handler()
    {
        using var response = await client.PostAsJsonAsync(
            Rota,
            new { nome = AdicionarExemplo.NomeReservado }
        );

        await AssertErroDeValidacaoEmNome(response);
        Assert.Equal(0, factory.Store.Count);
    }

    [Fact]
    public async Task Json_malformado_responde_400_sem_chamar_o_handler()
    {
        using var response = await PostJson("""{"nome":""");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(ProblemJsonMediaType, response.Content.Headers.ContentType?.MediaType);
        using var problem = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(JsonValueKind.Object, problem.RootElement.GetProperty("errors").ValueKind);
        Assert.Equal(0, factory.Store.Count);
    }

    [Fact]
    public async Task Post_valido_responde_201_com_location_do_id_criado()
    {
        using var response = await client.PostAsJsonAsync(Rota, new { nome = "Primeiro" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var resumo = await response.Content.ReadFromJsonAsync<Resumo>();
        Assert.NotNull(resumo);
        Assert.Equal("Primeiro", resumo.Nome);
        Assert.Equal($"{Rota}/{resumo.Id}", response.Headers.Location?.OriginalString);
        Assert.Equal(1, factory.Store.Count);
    }

    [Fact]
    public async Task Nome_duplicado_responde_409_com_problem_details()
    {
        using var primeiro = await client.PostAsJsonAsync(Rota, new { nome = "Repetido" });

        using var response = await client.PostAsJsonAsync(Rota, new { nome = "Repetido" });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal(ProblemJsonMediaType, response.Content.Headers.ContentType?.MediaType);
        using var problem = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(409, problem.RootElement.GetProperty("status").GetInt32());
        Assert.False(string.IsNullOrEmpty(problem.RootElement.GetProperty("detail").GetString()));
        Assert.Equal(1, factory.Store.Count);
    }

    [Fact]
    public async Task Tamanho_de_pagina_acima_de_100_devolve_100_itens()
    {
        AdicionarItens(101);

        var itens = await client.GetFromJsonAsync<List<Resumo>>($"{Rota}?tamanhoPagina=500");

        Assert.Equal(100, itens?.Count);
    }

    [Fact]
    public async Task Sem_tamanho_de_pagina_devolve_20_itens()
    {
        AdicionarItens(101);

        var itens = await client.GetFromJsonAsync<List<Resumo>>(Rota);

        Assert.Equal(20, itens?.Count);
    }

    [Fact]
    public async Task Pagina_seguinte_pula_os_itens_das_paginas_anteriores()
    {
        AdicionarItens(25);

        var itens = await client.GetFromJsonAsync<List<Resumo>>(
            $"{Rota}?pagina=2&tamanhoPagina=10"
        );

        Assert.Equal(
            Enumerable.Range(10, 10).Select(NomeDoItem),
            itens?.Select(item => item.Nome) ?? []
        );
    }

    [Theory]
    [InlineData("tamanhoPagina=0", "tamanhoPagina")]
    [InlineData("pagina=0", "pagina")]
    public async Task Pagina_ou_tamanho_abaixo_de_1_responde_400(string consulta, string campo)
    {
        using var response = await client.GetAsync($"{Rota}?{consulta}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(ProblemJsonMediaType, response.Content.Headers.ContentType?.MediaType);
        using var problem = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.True(problem.RootElement.GetProperty("errors").TryGetProperty(campo, out _));
    }

    private static string NomeDoItem(int indice) => $"Item {indice:D3}";

    private void AdicionarItens(int quantidade)
    {
        foreach (var indice in Enumerable.Range(0, quantidade))
        {
            factory.Store.TryAdd(new Resumo(Guid.NewGuid(), NomeDoItem(indice)));
        }
    }

    private Task<HttpResponseMessage> PostJson(string corpo) =>
        client.PostAsync(Rota, new StringContent(corpo, Encoding.UTF8, "application/json"));

    private static async Task AssertErroDeValidacaoEmNome(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(ProblemJsonMediaType, response.Content.Headers.ContentType?.MediaType);
        using var problem = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(400, problem.RootElement.GetProperty("status").GetInt32());
        var errors = problem.RootElement.GetProperty("errors");
        Assert.True(errors.TryGetProperty("nome", out var mensagens));
        Assert.NotEmpty(mensagens.EnumerateArray());
        Assert.False(errors.TryGetProperty("Nome", out _));
    }
}
