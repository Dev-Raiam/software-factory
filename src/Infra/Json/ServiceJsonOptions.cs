using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Irrigacao.Api.Infra.Json;

public static class ServiceJsonOptions
{
    public const string TypeDiscriminatorPropertyName = "$type";

    public static JsonSerializerOptions Default { get; } = Create(JsonTypeAllowList.Service);

    public static JsonSerializerOptions Create(IReadOnlyList<AllowedJsonType> allowList)
    {
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        Configure(options, allowList);
        options.MakeReadOnly();
        return options;
    }

    public static void Configure(
        JsonSerializerOptions options,
        IReadOnlyList<AllowedJsonType> allowList
    )
    {
        options.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        options.PropertyNameCaseInsensitive = true;
        options.NumberHandling = JsonNumberHandling.AllowReadingFromString;
        options.TypeInfoResolver = (
            options.TypeInfoResolver ?? new DefaultJsonTypeInfoResolver()
        ).WithAddedModifier(typeInfo => RestrictPolymorphismToAllowList(typeInfo, allowList));
    }

    private static void RestrictPolymorphismToAllowList(
        JsonTypeInfo typeInfo,
        IReadOnlyList<AllowedJsonType> allowList
    )
    {
        var allowedDerivedTypes = allowList
            .Where(entry => entry.BaseType == typeInfo.Type)
            .ToList();

        if (allowedDerivedTypes.Count == 0)
        {
            if (typeInfo.PolymorphismOptions is not null)
            {
                typeInfo.PolymorphismOptions = null;
            }

            return;
        }

        var polymorphism = new JsonPolymorphismOptions
        {
            TypeDiscriminatorPropertyName = TypeDiscriminatorPropertyName,
            IgnoreUnrecognizedTypeDiscriminators = false,
            UnknownDerivedTypeHandling = JsonUnknownDerivedTypeHandling.FailSerialization,
        };
        foreach (var entry in allowedDerivedTypes)
        {
            polymorphism.DerivedTypes.Add(
                new JsonDerivedType(entry.DerivedType, entry.Discriminator)
            );
        }

        typeInfo.PolymorphismOptions = polymorphism;
    }
}
