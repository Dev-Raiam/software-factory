using Irrigacao.Api.Infra.Mediator;
using Irrigacao.Infra.Tests.Fixtures;
using Microsoft.Extensions.DependencyInjection;

namespace Irrigacao.Infra.Tests;

public sealed class MediatorServiceCollectionExtensionsTests
{
    [Fact]
    public void Varredura_registra_handlers_aninhados_nao_publicos_como_scoped()
    {
        var services = new ServiceCollection().AddMediator(typeof(RegistrarAmostra).Assembly);

        Assert.Contains(
            services,
            descriptor =>
                descriptor.ServiceType == typeof(ICommandHandler<RegistrarAmostra>)
                && descriptor.ImplementationType == typeof(RegistrarAmostra.Handler)
                && descriptor.Lifetime == ServiceLifetime.Scoped
        );
        Assert.Contains(
            services,
            descriptor =>
                descriptor.ServiceType == typeof(IQueryHandler<ObterAmostras>)
                && descriptor.ImplementationType == typeof(ObterAmostras.Handler)
                && descriptor.Lifetime == ServiceLifetime.Scoped
        );
    }

    [Fact]
    public void Handler_e_resolvido_so_com_a_extensao_de_varredura()
    {
        using var provider = new ServiceCollection()
            .AddMediator(typeof(RegistrarAmostra).Assembly)
            .BuildServiceProvider();
        using var scope = provider.CreateScope();

        var handler = scope.ServiceProvider.GetRequiredService<ICommandHandler<RegistrarAmostra>>();

        Assert.IsType<RegistrarAmostra.Handler>(handler);
    }

    [Fact]
    public void Varredura_repetida_nao_duplica_registros()
    {
        var assembly = typeof(RegistrarAmostra).Assembly;
        var services = new ServiceCollection().AddMediator(assembly).AddMediator(assembly);

        Assert.Single(services, descriptor => descriptor.ServiceType == typeof(IMediator));
        Assert.Single(
            services,
            descriptor => descriptor.ServiceType == typeof(ICommandHandler<RegistrarAmostra>)
        );
    }

    [Fact]
    public async Task Mediator_envia_o_comando_ao_handler_com_o_token_de_cancelamento()
    {
        using var provider = new ServiceCollection()
            .AddMediator(typeof(RegistrarAmostra).Assembly)
            .BuildServiceProvider();
        using var scope = provider.CreateScope();
        using var cancellation = new CancellationTokenSource();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

        var result = await mediator.Send(new RegistrarAmostra(), cancellation.Token);

        var handler = (RegistrarAmostra.Handler)
            scope.ServiceProvider.GetRequiredService<ICommandHandler<RegistrarAmostra>>();
        Assert.Equal(204, result.StatusCode);
        Assert.Equal(cancellation.Token, handler.ReceivedToken);
    }

    [Fact]
    public async Task Mediator_envia_a_query_ao_handler_do_seu_tipo()
    {
        using var provider = new ServiceCollection()
            .AddMediator(typeof(ObterAmostras).Assembly)
            .BuildServiceProvider();
        using var scope = provider.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

        var result = await mediator.Send(
            new ObterAmostras { TamanhoPagina = 7 },
            CancellationToken.None
        );

        Assert.Equal(200, result.StatusCode);
        Assert.Equal(7, result.Value);
    }
}
