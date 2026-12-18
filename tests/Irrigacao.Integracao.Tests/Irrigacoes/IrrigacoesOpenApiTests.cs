using System.Text.Json;

namespace Irrigacao.Integracao.Tests.Irrigacoes;

public sealed class IrrigacoesOpenApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Adicionar_irrigacao_documenta_os_status_a_tag_e_o_exemplo_de_entrada()
    {
        using var client = factory.CreateClient();

        using var document = JsonDocument.Parse(await client.GetStringAsync("/openapi/v1.json"));

        var post = document
            .RootElement.GetProperty("paths")
            .GetProperty("/v1/irrigacoes")
            .GetProperty("post");
        Assert.Equal(
            ["201", "400", "401", "403", "409"],
            post.GetProperty("responses").EnumerateObject().Select(status => status.Name).Order()
        );
        Assert.Equal(
            ["Irrigações"],
            post.GetProperty("tags").EnumerateArray().Select(t => t.GetString())
        );
        var exemplo = Assert.Single(
            document
                .RootElement.GetProperty("components")
                .GetProperty("schemas")
                .GetProperty("Request.Irrigacoes.AdicionarIrrigacao")
                .GetProperty("examples")
                .EnumerateArray()
        );
        Assert.Equal(
            [
                "identificacao",
                "quantidadeFiltrosRetencao",
                "quantidadeFiltrosSeguranca",
                "quantidadeSetores",
            ],
            exemplo.EnumerateObject().Select(campo => campo.Name).Order(StringComparer.Ordinal)
        );
    }

    [Fact]
    public async Task Alterar_identificacao_documenta_os_status_a_tag_e_o_exemplo_de_entrada()
    {
        using var client = factory.CreateClient();

        using var document = JsonDocument.Parse(await client.GetStringAsync("/openapi/v1.json"));

        var put = document
            .RootElement.GetProperty("paths")
            .GetProperty("/v1/irrigacoes/{irrigacaoId}/identificacao")
            .GetProperty("put");
        Assert.Equal(
            ["200", "400", "401", "403", "404", "409"],
            put.GetProperty("responses").EnumerateObject().Select(status => status.Name).Order()
        );
        Assert.Equal(
            ["Irrigações"],
            put.GetProperty("tags").EnumerateArray().Select(t => t.GetString())
        );
        var schema = document
            .RootElement.GetProperty("components")
            .GetProperty("schemas")
            .GetProperty("Request.Irrigacoes.AlterarIdentificacao");
        Assert.Equal(
            ["identificacao"],
            schema.GetProperty("properties").EnumerateObject().Select(campo => campo.Name)
        );
        var exemplo = Assert.Single(schema.GetProperty("examples").EnumerateArray());
        Assert.Equal(["identificacao"], exemplo.EnumerateObject().Select(campo => campo.Name));
    }

    [Fact]
    public async Task Documento_v1_publica_as_rotas_de_listagem_e_existencia_e_o_schema_da_listagem()
    {
        using var client = factory.CreateClient();

        using var document = JsonDocument.Parse(await client.GetStringAsync("/openapi/v1.json"));

        var root = document.RootElement;
        var paths = root.GetProperty("paths");
        Assert.True(paths.GetProperty("/v1/irrigacoes").TryGetProperty("get", out _));
        Assert.True(paths.GetProperty("/v1/irrigacoes/existencia").TryGetProperty("get", out _));
        var schemas = root.GetProperty("components").GetProperty("schemas");
        Assert.True(schemas.TryGetProperty("Response.Irrigacoes.Listagem", out _));
        Assert.True(schemas.TryGetProperty("Response.Irrigacoes.Existencia", out _));
    }
}
