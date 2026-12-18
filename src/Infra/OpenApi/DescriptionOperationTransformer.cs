using System.ComponentModel;
using System.Reflection;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Irrigacao.Api.Infra.OpenApi;

public sealed class DescriptionOperationTransformer : IOpenApiOperationTransformer
{
    public Task TransformAsync(
        OpenApiOperation operation,
        OpenApiOperationTransformerContext context,
        CancellationToken cancellationToken
    )
    {
        if (
            context.Description.ActionDescriptor is ControllerActionDescriptor action
            && action.MethodInfo.GetCustomAttribute<DescriptionAttribute>() is { } description
        )
        {
            operation.Description = description.Description;
        }

        return Task.CompletedTask;
    }
}
