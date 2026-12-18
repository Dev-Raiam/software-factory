using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace Irrigacao.Integracao.Tests;

public sealed class GlobalExceptionHandlerTests
{
    private const string FailingRoute = "/teste/falha";
    private const string MarkerMessage = "marcador-de-detalhe-interno-9f3c";
    private const string ProblemJsonMediaType = "application/problem+json";

    [Theory]
    [InlineData("Development")]
    [InlineData("Production")]
    public async Task Excecao_nao_tratada_responde_problem_details_sem_detalhe_interno(
        string environment
    )
    {
        await using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment(environment);
            builder.UseSetting("Integrations:Automacao:BaseUrl", "http://automacao.teste");
            builder.UseSetting("Integrations:Setores:BaseUrl", "http://setores.teste");
            builder.UseSetting(
                "Integrations:FiltrosRetencao:BaseUrl",
                "http://filtros-retencao.teste"
            );
            builder.UseSetting(
                "Integrations:FiltrosSeguranca:BaseUrl",
                "http://filtros-seguranca.teste"
            );
            builder.ConfigureServices(services =>
                services.AddSingleton<IStartupFilter, FailingRouteStartupFilter>()
            );
        });
        using var client = factory.CreateClient();

        using var response = await client.GetAsync(FailingRoute);
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Equal(ProblemJsonMediaType, response.Content.Headers.ContentType?.MediaType);
        using var problem = JsonDocument.Parse(body);
        Assert.Equal(500, problem.RootElement.GetProperty("status").GetInt32());
        Assert.DoesNotContain(MarkerMessage, body);
        Assert.DoesNotContain(nameof(InvalidOperationException), body);
        Assert.DoesNotContain("   at ", body);
    }

    private sealed class FailingRouteStartupFilter : IStartupFilter
    {
        public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) =>
            app =>
            {
                next(app);
                app.Map(
                    FailingRoute,
                    failing => failing.Run(_ => throw new InvalidOperationException(MarkerMessage))
                );
            };
    }
}
