using Irrigacao.Api.Infra.Mediator;
using Irrigacao.Integracao.Tests.Features.Exemplo;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace Irrigacao.Integracao.Tests;

public sealed class ExemploApiFactory : WebApplicationFactory<Program>
{
    public ExemploStore Store => Services.GetRequiredService<ExemploStore>();

    protected override void ConfigureWebHost(IWebHostBuilder builder) =>
        builder.ConfigureServices(services =>
        {
            services.AddSingleton<ExemploStore>();
            services.AddControllers().AddApplicationPart(typeof(ExemploApiFactory).Assembly);
            services.AddMediator(typeof(ExemploApiFactory).Assembly);
        });
}
