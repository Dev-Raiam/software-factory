using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Irrigacao.Api.Infra.Outbox;

public static class OutboxServiceCollectionExtensions
{
    public static IServiceCollection AddOutboxPublisher(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.TryAddSingleton<IOutboxTransport, LogOutboxTransport>();
        services.AddScoped<OutboxPublisher>();
        services.AddHostedService<OutboxPublisherService>();

        return services;
    }
}
