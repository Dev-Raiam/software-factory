using Irrigacao.Api.Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace Irrigacao.Api.Infra.Outbox;

public sealed class OutboxPublisher(
    IrrigacaoDbContext context,
    IOutboxTransport transport,
    TimeProvider timeProvider
)
{
    public const int BatchSize = 50;
    public static readonly TimeSpan BaseRetryDelay = TimeSpan.FromSeconds(5);
    public static readonly TimeSpan MaxRetryDelay = TimeSpan.FromMinutes(5);

    public async Task PublishBatch(CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var pending = await context
            .Set<OutboxMessage>()
            .AsNoTracking()
            .TagWith($"{nameof(OutboxPublisher)}.{nameof(PublishBatch)}")
            .Where(message =>
                message.PublishedAt == null
                && (message.NextAttemptAt == null || message.NextAttemptAt <= now)
            )
            .OrderBy(message => message.OccurredAt)
            .Take(BatchSize)
            .ToListAsync(cancellationToken);

        foreach (var message in pending)
        {
            await Publish(message, cancellationToken);
        }
    }

    public static TimeSpan RetryDelay(int attempts)
    {
        var exponent = Math.Min(attempts - 1, 30);
        var delay = BaseRetryDelay * Math.Pow(2, exponent);
        return delay < MaxRetryDelay ? delay : MaxRetryDelay;
    }

    private async Task Publish(OutboxMessage message, CancellationToken cancellationToken)
    {
        try
        {
            await transport.Send(message.Id, message.Type, message.Payload, cancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            await MarkFailed(message, exception, cancellationToken);
            return;
        }

        await MarkPublished(message, cancellationToken);
    }

    private Task MarkPublished(OutboxMessage message, CancellationToken cancellationToken)
    {
        var publishedAt = timeProvider.GetUtcNow();
        return context
            .Set<OutboxMessage>()
            .TagWith($"{nameof(OutboxPublisher)}.{nameof(PublishBatch)}.{nameof(MarkPublished)}")
            .Where(stored => stored.Id == message.Id)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(stored => stored.PublishedAt, publishedAt),
                cancellationToken
            );
    }

    private Task MarkFailed(
        OutboxMessage message,
        Exception exception,
        CancellationToken cancellationToken
    )
    {
        var attempts = message.Attempts + 1;
        var nextAttemptAt = timeProvider.GetUtcNow() + RetryDelay(attempts);
        var lastError = OutboxMessage.TruncateError(
            $"{exception.GetType().Name}: {exception.Message}"
        );
        return context
            .Set<OutboxMessage>()
            .TagWith($"{nameof(OutboxPublisher)}.{nameof(PublishBatch)}.{nameof(MarkFailed)}")
            .Where(stored => stored.Id == message.Id)
            .ExecuteUpdateAsync(
                setters =>
                    setters
                        .SetProperty(stored => stored.Attempts, attempts)
                        .SetProperty(stored => stored.NextAttemptAt, nextAttemptAt)
                        .SetProperty(stored => stored.LastError, lastError),
                cancellationToken
            );
    }
}
