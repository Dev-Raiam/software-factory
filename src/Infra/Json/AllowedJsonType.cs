namespace Irrigacao.Api.Infra.Json;

public sealed record AllowedJsonType(Type BaseType, Type DerivedType, string Discriminator);
