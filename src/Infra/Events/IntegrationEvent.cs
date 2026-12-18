using System.Text.Json.Serialization;

namespace Irrigacao.Api.Infra.Events;

public abstract class IntegrationEvent(DateTimeOffset occurredAt)
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public DateTimeOffset OccurredAt { get; } = occurredAt.ToUniversalTime();

    [JsonIgnore]
    public string ContractName => DeclaredContractName;

    protected abstract string DeclaredContractName { get; }
}
