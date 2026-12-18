namespace Irrigacao.Api.Infra.Outbox;

public sealed partial class LogOutboxTransport(ILogger<LogOutboxTransport> logger)
    : IOutboxTransport
{
    public Task Send(
        Guid eventId,
        string contractName,
        string payload,
        CancellationToken cancellationToken
    )
    {
        LogEventPublished(logger, eventId, contractName);
        return Task.CompletedTask;
    }

    [LoggerMessage(
        Level = LogLevel.Information,
        Message = "Evento de integração {EventId} do contrato {ContractName} publicado."
    )]
    private static partial void LogEventPublished(
        ILogger logger,
        Guid eventId,
        string contractName
    );
}
