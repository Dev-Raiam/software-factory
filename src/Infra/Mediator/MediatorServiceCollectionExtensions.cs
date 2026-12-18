using System.Reflection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Irrigacao.Api.Infra.Mediator;

public static class MediatorServiceCollectionExtensions
{
    private static readonly Type[] HandlerInterfaces =
    [
        typeof(ICommandHandler<>),
        typeof(IQueryHandler<>),
    ];

    public static IServiceCollection AddMediator(
        this IServiceCollection services,
        Assembly handlersAssembly
    )
    {
        services.TryAddScoped<IMediator, ServiceProviderMediator>();

        var registrations = handlersAssembly
            .GetTypes()
            .Where(type =>
                type is { IsAbstract: false, IsInterface: false, IsGenericTypeDefinition: false }
            )
            .SelectMany(type =>
                type.GetInterfaces()
                    .Where(contract =>
                        contract.IsGenericType
                        && HandlerInterfaces.Contains(contract.GetGenericTypeDefinition())
                    )
                    .Select(contract => ServiceDescriptor.Scoped(contract, type))
            );

        foreach (var registration in registrations)
        {
            services.TryAddEnumerable(registration);
        }

        return services;
    }
}
