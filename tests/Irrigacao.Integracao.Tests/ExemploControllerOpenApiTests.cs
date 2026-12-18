using System.Net;
using System.Text.Json;

namespace Irrigacao.Integracao.Tests;

public sealed class ExemploControllerOpenApiTests(ExemploApiFactory factory)
    : IClassFixture<ExemploApiFactory>
{
    private const string DocumentRoute = "/openapi/v1.json";

    [Fact]
    public async Task Documento_v1_publica_a_rota_e_os_schemas_nomeados_pela_feature()
    {
        using var client = factory.CreateClient();

        using var response = await client.GetAsync(DocumentRoute);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var root = document.RootElement;
        Assert.True(root.GetProperty("paths").TryGetProperty("/v1/exemplos", out _));
        var schemas = root.GetProperty("components").GetProperty("schemas");
        Assert.True(schemas.TryGetProperty("Request.Exemplo.AdicionarExemplo", out _));
        Assert.True(schemas.TryGetProperty("Response.Exemplo.Resumo", out _));
    }

    [Fact]
    public async Task Operacao_publica_a_descricao_do_atributo_description()
    {
        using var client = factory.CreateClient();

        using var document = JsonDocument.Parse(await client.GetStringAsync(DocumentRoute));

        var post = document
            .RootElement.GetProperty("paths")
            .GetProperty("/v1/exemplos")
            .GetProperty("post");
        Assert.Equal(
            "Adiciona um exemplo com nome único.",
            post.GetProperty("description").GetString()
        );
    }

    [Fact]
    public async Task Paginacao_aparece_so_como_pagina_e_tamanho_pagina()
    {
        using var client = factory.CreateClient();

        using var document = JsonDocument.Parse(await client.GetStringAsync(DocumentRoute));

        var parametros = document
            .RootElement.GetProperty("paths")
            .GetProperty("/v1/exemplos")
            .GetProperty("get")
            .GetProperty("parameters")
            .EnumerateArray()
            .Select(parametro => parametro.GetProperty("name").GetString());
        Assert.Equal(["pagina", "tamanhoPagina"], parametros);
    }
}
