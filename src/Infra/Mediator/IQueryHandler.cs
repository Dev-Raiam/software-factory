using Irrigacao.Api.Infra.Results;

namespace Irrigacao.Api.Infra.Mediator;

public interface IQueryHandler<in TQuery>
    where TQuery : Query
{
    Task<ResponseResult> Handle(TQuery request, CancellationToken cancellationToken);
}
