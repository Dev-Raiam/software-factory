using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Irrigacao.Arquitetura.Tests;

internal sealed record ControllerAuthorizationViolation(Type Controller, string Action)
{
    public override string ToString() => $"{Controller.FullName}.{Action}";
}

internal static class ControllerAuthorizationDetector
{
    public static IReadOnlyList<ControllerAuthorizationViolation> FindViolations(
        IEnumerable<Type> types
    ) =>
        types
            .Where(type =>
                type.IsClass && !type.IsAbstract && type.IsAssignableTo(typeof(ControllerBase))
            )
            .SelectMany(controller =>
                Actions(controller)
                    .Where(action => !IsCovered(controller) && !IsCovered(action))
                    .Select(action => new ControllerAuthorizationViolation(controller, action.Name))
            )
            .ToList();

    private static IEnumerable<MethodInfo> Actions(Type controller) =>
        controller
            .GetMethods(BindingFlags.Instance | BindingFlags.Public)
            .Where(method =>
                !method.IsSpecialName
                && method.DeclaringType is { } declaring
                && declaring != typeof(ControllerBase)
                && declaring != typeof(Controller)
                && declaring.IsAssignableTo(typeof(ControllerBase))
                && !method.IsDefined(typeof(NonActionAttribute), inherit: true)
            );

    private static bool IsCovered(MemberInfo member)
    {
        var attributes = member.GetCustomAttributes(inherit: true);
        return attributes.OfType<IAllowAnonymous>().Any()
            || attributes
                .OfType<IAuthorizeData>()
                .Any(authorize => !string.IsNullOrWhiteSpace(authorize.Policy));
    }
}
