using Irrigacao.Api.Infra.Data;
using Irrigacao.Api.Infra.Events;
using Microsoft.EntityFrameworkCore;

namespace Irrigacao.Api.Infra.Mediator;

public abstract class CommandHandler : RequestHandler
{
    private readonly List<IntegrationEvent> pendingEvents = [];

    public void AddEvent(IntegrationEvent integrationEvent) => pendingEvents.Add(integrationEvent);

    protected async Task Commit<TContexto>(
        IUnitOfWork<TContexto> unitOfWork,
        CancellationToken cancellationToken
    )
        where TContexto : DbContext
    {
        await unitOfWork.Commit(pendingEvents.ToList(), cancellationToken);
        pendingEvents.Clear();
    }
}
