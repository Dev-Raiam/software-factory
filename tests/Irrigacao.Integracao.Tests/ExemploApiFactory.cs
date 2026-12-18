using Irrigacao.Api.Infra.Mediator;
using Irrigacao.Api.Infra.Tenancy;
using Irrigacao.Integracao.Tests.Dados;
using Irrigacao.Integracao.Tests.Features.Exemplo;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Irrigacao.Integracao.Tests;

public class ExemploApiFactory : ApiFactory
{
    public ExemploStore Store => Services.GetRequiredService<ExemploStore>();

    protected virtual string ConnectionStringDoContextoDeTeste => ConnectionStringDoHost;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.ConfigureServices(services =>
        {
            services.AddSingleton<ExemploStore>();
            services.AddScoped(serviceProvider => new ContextoDeTeste(
                new DbContextOptionsBuilder<ContextoDeTeste>()
                    .UseSqlServer(ConnectionStringDoContextoDeTeste)
                    .Options,
                serviceProvider.GetRequiredService<ICurrentTenant>()
            ));
            services.AddControllers().AddApplicationPart(typeof(ExemploApiFactory).Assembly);
            services.AddMediator(typeof(ExemploApiFactory).Assembly);
        });
    }
}
