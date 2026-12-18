using Microsoft.AspNetCore.Hosting;

namespace Irrigacao.Integracao.Tests.Autenticacao;

public sealed class CorsTests(ExemploApiFactory factory) : IClassFixture<ExemploApiFactory>
{
    private const string OrigemPermitida = "https://permitido.example";

    [Fact]
    public async Task Origem_fora_da_lista_nao_recebe_allow_origin()
    {
        using var response = await Preflight("https://outro.example");

        Assert.False(response.Headers.Contains("Access-Control-Allow-Origin"));
    }

    [Fact]
    public async Task Origem_da_lista_recebe_allow_origin_igual_a_ela()
    {
        using var response = await Preflight(OrigemPermitida);

        Assert.Equal([OrigemPermitida], response.Headers.GetValues("Access-Control-Allow-Origin"));
    }

    private async Task<HttpResponseMessage> Preflight(string origem)
    {
        using var client = factory
            .WithWebHostBuilder(builder =>
                builder.UseSetting("Cors:AllowedOrigins:0", OrigemPermitida)
            )
            .CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Options, "/v1/exemplos");
        request.Headers.Add("Origin", origem);
        request.Headers.Add("Access-Control-Request-Method", "GET");
        return await client.SendAsync(request);
    }
}
