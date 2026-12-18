using System.Net;
using Irrigacao.Integracao.Tests.Integrations;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Irrigacao.Integracao.Tests;

public sealed class OpenApiDocumentTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Theory]
    [InlineData("Development")]
    [InlineData("Production")]
    public async Task Documento_v1_e_servido_sem_autenticacao_em_qualquer_ambiente(
        string environment
    )
    {
        using var client = factory
            .WithWebHostBuilder(builder =>
                builder.UseEnvironment(environment).UseIntegrationBaseUrls()
            )
            .CreateClient();

        using var response = await client.GetAsync("/openapi/v1.json");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
