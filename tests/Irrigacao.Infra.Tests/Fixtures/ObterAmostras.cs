using Irrigacao.Api.Infra.Mediator;
using Irrigacao.Api.Infra.Results;

namespace Irrigacao.Infra.Tests.Fixtures;

public sealed class ObterAmostras : QueryFilter
{
    internal sealed class Handler : QueryHandler, IQueryHandler<ObterAmostras>
    {
        public Task<ResponseResult> Handle(
            ObterAmostras request,
            CancellationToken cancellationToken
        ) => Task.FromResult(ResponseResult.Ok(request.Take()));
    }
}
