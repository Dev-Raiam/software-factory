using System.Reflection;
using Irrigacao.Api.Infra.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Irrigacao.Arquitetura.Tests;

internal sealed record ControllerDataAccessViolation(Type Controller, Type DataType)
{
    public override string ToString() => $"{Controller.FullName}: {DataType.FullName}";
}

internal static class ControllerDataAccessDetector
{
    private const BindingFlags AllMembers =
        BindingFlags.Instance
        | BindingFlags.Static
        | BindingFlags.Public
        | BindingFlags.NonPublic
        | BindingFlags.DeclaredOnly;

    public static IReadOnlyList<ControllerDataAccessViolation> FindViolations(
        IEnumerable<Type> types
    ) =>
        types
            .Where(type => type.IsClass && type.IsAssignableTo(typeof(ControllerBase)))
            .SelectMany(controller =>
                ReferencedTypes(controller)
                    .SelectMany(Unwrap)
                    .Where(IsDataAccess)
                    .Distinct()
                    .Select(dataType => new ControllerDataAccessViolation(controller, dataType))
            )
            .ToList();

    private static IEnumerable<Type> ReferencedTypes(Type controller) =>
        controller
            .GetFields(AllMembers)
            .Select(field => field.FieldType)
            .Concat(controller.GetProperties(AllMembers).Select(property => property.PropertyType))
            .Concat(
                controller
                    .GetConstructors(AllMembers)
                    .SelectMany(constructor => constructor.GetParameters())
                    .Select(parameter => parameter.ParameterType)
            )
            .Concat(
                controller
                    .GetMethods(AllMembers)
                    .SelectMany(method =>
                        method
                            .GetParameters()
                            .Select(parameter => parameter.ParameterType)
                            .Append(method.ReturnType)
                    )
            );

    private static IEnumerable<Type> Unwrap(Type type)
    {
        if (type.HasElementType)
        {
            return Unwrap(type.GetElementType()!);
        }

        return type.IsGenericType
            ? type.GetGenericArguments().SelectMany(Unwrap).Prepend(type)
            : [type];
    }

    private static bool IsDataAccess(Type type) =>
        type.IsAssignableTo(typeof(DbContext))
        || (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(IUnitOfWork<>))
        || type.GetInterfaces()
            .Any(contract =>
                contract.IsGenericType
                && contract.GetGenericTypeDefinition() == typeof(IUnitOfWork<>)
            );
}
