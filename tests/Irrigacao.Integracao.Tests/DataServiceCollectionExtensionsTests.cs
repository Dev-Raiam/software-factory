using Irrigacao.Api.Infra.Data;
using Irrigacao.Integracao.Tests.Integrations;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Irrigacao.Integracao.Tests;

public sealed class DataServiceCollectionExtensionsTests
{
    [Fact]
    public void Host_nao_inicia_sem_connection_string()
    {
        using var factory = new ApiFactory().WithWebHostBuilder(builder =>
            builder.UseSetting(ApiFactory.ConnectionStringKey, string.Empty)
        );

        var exception = Assert.Throws<OptionsValidationException>(() => factory.CreateClient());

        Assert.Contains(nameof(ConnectionStringOptions.Irrigacao), exception.Message);
    }

    [Theory]
    [InlineData("Development", true)]
    [InlineData("Production", false)]
    public void Log_de_dados_sensiveis_so_fica_ligado_em_development(
        string environment,
        bool ligado
    )
    {
        using var factory = new ApiFactory().WithWebHostBuilder(builder =>
            builder.UseEnvironment(environment).UseIntegrationBaseUrls()
        );
        using var scope = factory.Services.CreateScope();

        var context = scope.ServiceProvider.GetRequiredService<IrrigacaoDbContext>();

        var options = context.GetService<IDbContextOptions>();
        Assert.Equal(
            ligado,
            options.FindExtension<CoreOptionsExtension>()!.IsSensitiveDataLoggingEnabled
        );
    }
}
