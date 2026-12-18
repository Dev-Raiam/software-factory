using Irrigacao.Api.Infra.Integrations.Automacao;
using Irrigacao.Integracao.Tests.Dados;
using Irrigacao.Integracao.Tests.Integrations.Fakes;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace Irrigacao.Integracao.Tests;

public sealed class IrrigacoesApiFactory(BancoDeTestes banco) : ApiFactory
{
    public FakeAutomacaoGateway Automacao { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder
            .UseSetting(ConnectionStringKey, banco.ConnectionString)
            .ConfigureTestServices(services =>
            {
                services.AddSingleton<IAutomacaoGateway>(Automacao);
            });
    }
}
