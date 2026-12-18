using Irrigacao.Api.Infra.Mediator;
using Irrigacao.Api.Infra.Results;

namespace Irrigacao.Integracao.Tests.Features.Exemplo;

public sealed class ObterExemplos : QueryFilter
{
    internal sealed class Handler(ExemploStore store) : QueryHandler, IQueryHandler<ObterExemplos>
    {
        public Task<ResponseResult> Handle(
            ObterExemplos request,
            CancellationToken cancellationToken
        ) => Task.FromResult(ResponseResult.Ok(store.Page(request.Skip(), request.Take())));
    }
}
