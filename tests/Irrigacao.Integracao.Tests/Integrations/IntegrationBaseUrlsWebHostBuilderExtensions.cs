using Microsoft.AspNetCore.Hosting;

namespace Irrigacao.Integracao.Tests.Integrations;

public static class IntegrationBaseUrlsWebHostBuilderExtensions
{
    public static IWebHostBuilder UseIntegrationBaseUrls(this IWebHostBuilder builder) =>
        builder
            .UseSetting("Integrations:Automacao:BaseUrl", GatewayHost.AutomacaoBaseUrl)
            .UseSetting("Integrations:Setores:BaseUrl", GatewayHost.SetoresBaseUrl)
            .UseSetting("Integrations:FiltrosRetencao:BaseUrl", GatewayHost.FiltrosRetencaoBaseUrl)
            .UseSetting(
                "Integrations:FiltrosSeguranca:BaseUrl",
                GatewayHost.FiltrosSegurancaBaseUrl
            );
}
