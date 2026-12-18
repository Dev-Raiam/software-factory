using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Options;

namespace Irrigacao.Integracao.Tests;

public sealed class ServiceOptionsTests
{
    [Fact]
    public void Host_nao_inicia_sem_nome_do_servico()
    {
        using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            builder.UseSetting("Service:Name", string.Empty)
        );

        var exception = Assert.Throws<OptionsValidationException>(() => factory.CreateClient());

        Assert.Contains("Name", exception.Message);
    }
}
