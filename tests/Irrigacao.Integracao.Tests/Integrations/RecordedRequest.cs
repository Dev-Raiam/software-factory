namespace Irrigacao.Integracao.Tests.Integrations;

public sealed record RecordedRequest(
    HttpMethod Method,
    Uri Uri,
    bool HasAuthorizationHeader,
    string? Body
);
