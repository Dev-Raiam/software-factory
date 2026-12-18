namespace Irrigacao.Arquitetura.Tests;

internal enum HandlerViolationKind
{
    HandlesMoreThanOneRequest,
    AggregatingName,
    NotNestedHandlerOfItsRequest,
}

internal sealed record HandlerViolation(Type Type, HandlerViolationKind Kind)
{
    public override string ToString() => $"{Type.FullName}: {Kind}";
}

internal static class HandlerAggregationDetector
{
    public const string InfraNamespace = "Irrigacao.Api.Infra";
    public const string HandlerTypeName = "Handler";

    private static readonly string[] AggregatingSuffixes =
    [
        "CommandHandler",
        "QueryHandler",
        "Queries",
    ];

    private static readonly Type[] HandlerInterfaces =
    [
        typeof(Irrigacao.Api.Infra.Mediator.ICommandHandler<>),
        typeof(Irrigacao.Api.Infra.Mediator.IQueryHandler<>),
    ];

    public static IReadOnlyList<HandlerViolation> FindViolations(IEnumerable<Type> types) =>
        types.SelectMany(Violations).ToList();

    private static IEnumerable<HandlerViolation> Violations(Type type)
    {
        if (
            !IsInInfra(type)
            && AggregatingSuffixes.Any(suffix =>
                TypeName(type).EndsWith(suffix, StringComparison.Ordinal)
            )
        )
        {
            yield return new HandlerViolation(type, HandlerViolationKind.AggregatingName);
        }

        if (type.IsAbstract || type.IsInterface)
        {
            yield break;
        }

        var requests = HandledRequests(type);

        if (requests.Count > 1)
        {
            yield return new HandlerViolation(type, HandlerViolationKind.HandlesMoreThanOneRequest);
        }

        if (requests.Any(request => !IsNestedHandlerOf(type, request)))
        {
            yield return new HandlerViolation(
                type,
                HandlerViolationKind.NotNestedHandlerOfItsRequest
            );
        }
    }

    private static List<Type> HandledRequests(Type type) =>
        type.GetInterfaces()
            .Where(contract =>
                contract.IsGenericType
                && HandlerInterfaces.Contains(contract.GetGenericTypeDefinition())
            )
            .Select(contract => contract.GetGenericArguments()[0])
            .Distinct()
            .ToList();

    private static bool IsNestedHandlerOf(Type type, Type request) =>
        type.IsNested && type.Name == HandlerTypeName && type.DeclaringType == request;

    private static bool IsInInfra(Type type) =>
        type.Namespace is { } name
        && (
            name == InfraNamespace
            || name.StartsWith($"{InfraNamespace}.", StringComparison.Ordinal)
        );

    private static string TypeName(Type type) =>
        type.Name.IndexOf('`') is var arityStart and >= 0 ? type.Name[..arityStart] : type.Name;
}
