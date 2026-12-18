using Irrigacao.Api.Infra.Events;
using Microsoft.EntityFrameworkCore;

namespace Irrigacao.Api.Infra.Data;

public interface IUnitOfWork<out TContexto>
    where TContexto : DbContext
{
    TContexto Context { get; }

    Task Commit(IEnumerable<IntegrationEvent> events, CancellationToken cancellationToken);
}
