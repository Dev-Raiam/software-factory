using Irrigacao.Integracao.Tests.Autenticacao;
using Irrigacao.Integracao.Tests.Dados;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Irrigacao.Integracao.Tests;

public class ApiFactory : WebApplicationFactory<Program>
{
    public const string ConnectionStringKey = "ConnectionStrings:Irrigacao";
    private const string BearerSection = "Authentication:Schemes:Bearer";

    public static string ConnectionStringDoHost { get; } =
        BancoDeTestes.ComBanco("IrrigacaoTestesHost");

    protected override void ConfigureWebHost(IWebHostBuilder builder) =>
        builder
            .UseSetting(ConnectionStringKey, ConnectionStringDoHost)
            .UseSetting($"{BearerSection}:ValidIssuer", Tokens.Emissor)
            .UseSetting($"{BearerSection}:ValidAudiences:0", Tokens.Audiencia)
            .UseSetting($"{BearerSection}:SigningKeys:0:Issuer", Tokens.Emissor)
            .UseSetting($"{BearerSection}:SigningKeys:0:Value", Tokens.ChaveDeAssinatura);
}
