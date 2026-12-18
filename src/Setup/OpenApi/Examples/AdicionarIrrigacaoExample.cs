using System.Text.Json.Nodes;
using Irrigacao.Api.Features.Irrigacoes;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Irrigacao.Api.Setup.OpenApi.Examples;

public sealed class AdicionarIrrigacaoExample : IOpenApiSchemaTransformer
{
    public Task TransformAsync(
        OpenApiSchema schema,
        OpenApiSchemaTransformerContext context,
        CancellationToken cancellationToken
    )
    {
        if (context.JsonTypeInfo.Type == typeof(AdicionarIrrigacao))
        {
            schema.Examples =
            [
                new JsonObject
                {
                    ["identificacao"] = "Pivô Norte",
                    ["quantidadeSetores"] = 3,
                    ["quantidadeFiltrosRetencao"] = 2,
                    ["quantidadeFiltrosSeguranca"] = 1,
                },
            ];
        }

        return Task.CompletedTask;
    }
}
