using System.Text.Json;

namespace Irrigacao.Api.Infra.Integrations;

internal static class IntegrationJsonOptions
{
    public static JsonSerializerOptions Serializer { get; } =
        new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
}
