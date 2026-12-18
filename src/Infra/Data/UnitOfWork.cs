using Irrigacao.Api.Infra.Events;
using Irrigacao.Api.Infra.Outbox;
using Microsoft.EntityFrameworkCore;

namespace Irrigacao.Api.Infra.Data;

public sealed class UnitOfWork<TContexto>(TContexto context) : IUnitOfWork<TContexto>
    where TContexto : DbContext
{
    public TContexto Context => context;

    public async Task Commit(
        IEnumerable<IntegrationEvent> events,
        CancellationToken cancellationToken
    )
    {
        var outboxMessages = events.Select(OutboxMessage.From).ToList();
        context.Set<OutboxMessage>().AddRange(outboxMessages);

        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            foreach (var outboxMessage in outboxMessages)
            {
                context.Entry(outboxMessage).State = EntityState.Detached;
            }

            throw;
        }
    }
}
