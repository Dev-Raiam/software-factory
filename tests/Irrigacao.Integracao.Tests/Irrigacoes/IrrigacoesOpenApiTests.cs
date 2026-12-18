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
}
