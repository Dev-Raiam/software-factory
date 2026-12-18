using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Options;

namespace Irrigacao.Integracao.Tests.Integrations;

public sealed class IntegrationOptionsTests
{
    [Fact]
    public void Host_nao_inicia_sem_url_base_de_setores()
    {
        using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            builder.UseSetting("Integrations:Setores:BaseUrl", string.Empty)
        );

        var exception = Assert.Throws<OptionsValidationException>(() => factory.CreateClient());

        Assert.Contains("BaseUrl", exception.Message);
    }

    [Theory]
    [InlineData("Integrations:Automacao:BaseUrl", "")]
    [InlineData("Integrations:FiltrosRetencao:BaseUrl", "")]
    [InlineData("Integrations:FiltrosSeguranca:BaseUrl", "")]
    [InlineData("Integrations:Automacao:BaseUrl", "automacao.local")]
    [InlineData("Integrations:Setores:BaseUrl", "/setores")]
    [InlineData("Integrations:FiltrosRetencao:BaseUrl", "ftp://filtros.local")]
    [InlineData("Integrations:Setores:MaxRetryAttempts", "6")]
    [InlineData("Integrations:Automacao:TotalTimeout", "00:00:00")]
    [InlineData("Integrations:FiltrosSeguranca:AttemptTimeout", "00:00:00")]
    public void Host_nao_inicia_com_configuracao_de_integracao_invalida(string key, string value)
    {
        using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            builder.UseSetting(key, value)
        );

        Assert.Throws<OptionsValidationException>(() => factory.CreateClient());
    }
}
