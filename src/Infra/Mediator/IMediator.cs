using Irrigacao.Api.Infra.Results;

namespace Irrigacao.Api.Infra.Mediator;

public interface IMediator
{
    Task<ResponseResult> Send(Command command, CancellationToken cancellationToken);

    Task<ResponseResult> Send(Query query, CancellationToken cancellationToken);
}
