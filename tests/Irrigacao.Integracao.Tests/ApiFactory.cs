using Irrigacao.Integracao.Tests.Dados;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Irrigacao.Integracao.Tests;

public class ApiFactory : WebApplicationFactory<Program>
{
    public const string ConnectionStringKey = "ConnectionStrings:Irrigacao";

    public static string ConnectionStringDoHost { get; } =
        BancoDeTestes.ComBanco("IrrigacaoTestesHost");

    protected override void ConfigureWebHost(IWebHostBuilder builder) =>
        builder.UseSetting(ConnectionStringKey, ConnectionStringDoHost);
}
