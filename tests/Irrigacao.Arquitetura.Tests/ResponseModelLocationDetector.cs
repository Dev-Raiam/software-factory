using Microsoft.AspNetCore.Mvc;

namespace Irrigacao.Arquitetura.Tests;

internal sealed record ResponseModelViolation(Type Controller, Type Model)
{
    public override string ToString() => $"{Controller.FullName}: {Model.FullName}";
}

internal static class ResponseModelLocationDetector
{
    public const string ResponseNamespaceSuffix = ".Response";

    private static readonly Type[] ExemptTypes =
    [
        typeof(ProblemDetails),
        typeof(ValidationProblemDetails),
    ];

    public static IReadOnlyList<ResponseModelViolation> FindViolations(IEnumerable<Type> types) =>
        types
            .Where(IsController)
            .SelectMany(controller =>
                DeclaredResponseTypes(controller)
                    .Select(ElementType)
                    .Where(model => !IsAllowed(model))
                    .Distinct()
                    .Select(model => new ResponseModelViolation(controller, model))
            )
            .ToList();

    private static bool IsController(Type type) =>
        type is { IsClass: true, IsAbstract: false } && type.IsAssignableTo(typeof(ControllerBase));

    private static IEnumerable<Type> DeclaredResponseTypes(Type controller) =>
        controller
            .GetCustomAttributes(typeof(ProducesResponseTypeAttribute), inherit: true)
            .Concat(
                controller
                    .GetMethods()
                    .SelectMany(method =>
                        method.GetCustomAttributes(
                            typeof(ProducesResponseTypeAttribute),
                            inherit: true
                        )
                    )
            )
            .Cast<ProducesResponseTypeAttribute>()
            .Select(attribute => attribute.Type)
            .Where(type => type is not null && type != typeof(void));

    private static Type ElementType(Type type)
    {
        if (type.IsArray)
        {
            return ElementType(type.GetElementType()!);
        }

        var enumerable =
            type == typeof(string)
                ? null
                : type.GetInterfaces()
                    .Append(type)
                    .FirstOrDefault(contract =>
                        contract.IsGenericType
                        && contract.GetGenericTypeDefinition() == typeof(IEnumerable<>)
                    );

        return enumerable is null ? type : ElementType(enumerable.GetGenericArguments()[0]);
    }

    private static bool IsAllowed(Type model) =>
        ExemptTypes.Contains(model)
        || (model.Namespace?.EndsWith(ResponseNamespaceSuffix, StringComparison.Ordinal) ?? false);
}
