using System.Collections.Concurrent;
using System.Reflection;
using Irrigacao.Api.Infra.Results;

namespace Irrigacao.Api.Infra.Mediator;

internal sealed class ServiceProviderMediator(IServiceProvider serviceProvider) : IMediator
{
    private delegate Task<ResponseResult> Dispatch(
        IServiceProvider serviceProvider,
        object request,
        CancellationToken cancellationToken
    );

    private static readonly ConcurrentDictionary<Type, Dispatch> Dispatchers = new();

    private static readonly MethodInfo DispatchCommandMethod =
        typeof(ServiceProviderMediator).GetMethod(
            nameof(DispatchCommand),
            BindingFlags.NonPublic | BindingFlags.Static
        )!;

    private static readonly MethodInfo DispatchQueryMethod =
        typeof(ServiceProviderMediator).GetMethod(
            nameof(DispatchQuery),
            BindingFlags.NonPublic | BindingFlags.Static
        )!;

    public Task<ResponseResult> Send(Command command, CancellationToken cancellationToken) =>
        DispatcherFor(command.GetType(), DispatchCommandMethod)(
            serviceProvider,
            command,
            cancellationToken
        );

    public Task<ResponseResult> Send(Query query, CancellationToken cancellationToken) =>
        DispatcherFor(query.GetType(), DispatchQueryMethod)(
            serviceProvider,
            query,
            cancellationToken
        );

    private static Dispatch DispatcherFor(Type requestType, MethodInfo genericDispatch) =>
        Dispatchers.GetOrAdd(
            requestType,
            type => genericDispatch.MakeGenericMethod(type).CreateDelegate<Dispatch>()
        );

    private static Task<ResponseResult> DispatchCommand<TCommand>(
        IServiceProvider serviceProvider,
        object request,
        CancellationToken cancellationToken
    )
        where TCommand : Command =>
        serviceProvider
            .GetRequiredService<ICommandHandler<TCommand>>()
            .Handle((TCommand)request, cancellationToken);

    private static Task<ResponseResult> DispatchQuery<TQuery>(
        IServiceProvider serviceProvider,
        object request,
        CancellationToken cancellationToken
    )
        where TQuery : Query =>
        serviceProvider
            .GetRequiredService<IQueryHandler<TQuery>>()
            .Handle((TQuery)request, cancellationToken);
}
