using System.Text.Json;
using Irrigacao.Api.Infra.Events;
using Irrigacao.Api.Infra.Json;

namespace Irrigacao.Api.Infra.Outbox;

public sealed class OutboxMessage
{
    public const int TypeMaxLength = 200;
    public const int LastErrorMaxLength = 2000;

    private OutboxMessage() { }

    public Guid Id { get; private set; }

    public string Type { get; private set; } = string.Empty;

    public string Payload { get; private set; } = string.Empty;

    public DateTimeOffset OccurredAt { get; private set; }

    public int Attempts { get; private set; }

    public DateTimeOffset? NextAttemptAt { get; private set; }

    public DateTimeOffset? PublishedAt { get; private set; }

    public string? LastError { get; private set; }

    public static OutboxMessage From(IntegrationEvent integrationEvent) =>
        new()
        {
            Id = integrationEvent.Id,
            Type = integrationEvent.ContractName,
            Payload = JsonSerializer.Serialize(
                integrationEvent,
                integrationEvent.GetType(),
                ServiceJsonOptions.Default
            ),
            OccurredAt = integrationEvent.OccurredAt,
        };

    public static string TruncateError(string error) =>
        error.Length <= LastErrorMaxLength ? error : error[..LastErrorMaxLength];
}
