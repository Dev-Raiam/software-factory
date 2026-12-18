using System.Text.Json.Serialization.Metadata;
using Irrigacao.Api.Infra.Mediator;
using Microsoft.AspNetCore.OpenApi;

namespace Irrigacao.Api.Infra.OpenApi;

public static class SchemaReferenceNaming
{
    public const string FeaturesSegment = "Features";
    public const string ResponseSegment = "Response";
    public const string RequestPrefix = "Request";

    public static string? CreateReferenceId(JsonTypeInfo jsonTypeInfo) =>
        FeatureSchemaName(jsonTypeInfo.Type)
        ?? OpenApiOptions.CreateDefaultSchemaReferenceId(jsonTypeInfo);

    public static string? FeatureSchemaName(Type type)
    {
        var segments = (type.Namespace ?? string.Empty).Split('.');
        var featuresIndex = Array.IndexOf(segments, FeaturesSegment);
        if (featuresIndex < 0)
        {
            return null;
        }

        var featurePath = segments[(featuresIndex + 1)..];

        if (featurePath is [_, .., ResponseSegment])
        {
            return string.Join('.', [ResponseSegment, .. featurePath[..^1], type.Name]);
        }

        var isRequest = type.IsAssignableTo(typeof(Command)) || type.IsAssignableTo(typeof(Query));
        if (isRequest && featurePath.Length > 0)
        {
            return string.Join('.', [RequestPrefix, .. featurePath, type.Name]);
        }

        return null;
    }
}
