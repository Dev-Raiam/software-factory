using Irrigacao.Integracao.Tests.Dados;
using Microsoft.AspNetCore.Hosting;

namespace Irrigacao.Integracao.Tests;

public sealed class IrrigacoesApiFactory(BancoMigrado banco) : ApiFactory
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.UseSetting(ConnectionStringKey, banco.ConnectionString);
    }
}
