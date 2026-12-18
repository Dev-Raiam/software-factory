using System.Text.Json.Nodes;
using Irrigacao.Api.Features.Irrigacoes;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Irrigacao.Api.Setup.OpenApi.Examples;

public sealed class AlterarIdentificacaoExample : IOpenApiSchemaTransformer
{
    public Task TransformAsync(
        OpenApiSchema schema,
        OpenApiSchemaTransformerContext context,
        CancellationToken cancellationToken
    )
    {
        if (context.JsonTypeInfo.Type == typeof(AlterarIdentificacao))
        {
            schema.Examples = [new JsonObject { ["identificacao"] = "Pivô Sul" }];
        }

        return Task.CompletedTask;
    }
}
