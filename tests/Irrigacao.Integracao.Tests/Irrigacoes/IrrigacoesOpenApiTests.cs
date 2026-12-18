using System.Text.Json;

namespace Irrigacao.Integracao.Tests.Irrigacoes;

public sealed class IrrigacoesOpenApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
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
