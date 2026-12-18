namespace Irrigacao.Api.Infra.Outbox;

public interface IOutboxTransport
{
    Task Send(
        Guid eventId,
        string contractName,
        string payload,
        CancellationToken cancellationToken
    );
}
