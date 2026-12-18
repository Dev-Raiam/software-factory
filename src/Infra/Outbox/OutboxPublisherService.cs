namespace Irrigacao.Api.Infra.Outbox;

public sealed partial class OutboxPublisherService(
    IServiceScopeFactory scopeFactory,
    TimeProvider timeProvider,
    ILogger<OutboxPublisherService> logger
) : BackgroundService
{
    public static readonly TimeSpan PollingInterval = TimeSpan.FromSeconds(5);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await RunCycle(stoppingToken);

            try
            {
                await Task.Delay(PollingInterval, timeProvider, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
        }
    }

    private async Task RunCycle(CancellationToken stoppingToken)
    {
        try
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            await scope
                .ServiceProvider.GetRequiredService<OutboxPublisher>()
                .PublishBatch(stoppingToken);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { }
        catch (Exception exception)
        {
            LogCycleFailed(logger, exception);
        }
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "Falha no ciclo de publicação do Outbox.")]
    private static partial void LogCycleFailed(ILogger logger, Exception exception);
}
