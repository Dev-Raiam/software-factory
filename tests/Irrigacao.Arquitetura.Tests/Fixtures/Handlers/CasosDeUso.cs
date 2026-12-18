using Irrigacao.Api.Infra.Mediator;
using Irrigacao.Api.Infra.Results;

namespace Irrigacao.Arquitetura.Tests.Fixtures.Handlers;

public sealed class CriarValido : Command
{
    internal sealed class Handler : CommandHandler, ICommandHandler<CriarValido>
    {
        public Task<ResponseResult> Handle(
            CriarValido request,
            CancellationToken cancellationToken
        ) => Task.FromResult(ResponseResult.NoContent());
    }
}

public sealed class ObterValidos : QueryFilter
{
    internal sealed class Handler : QueryHandler, IQueryHandler<ObterValidos>
    {
        public Task<ResponseResult> Handle(
            ObterValidos request,
            CancellationToken cancellationToken
        ) => Task.FromResult(ResponseResult.NoContent());
    }
}

public sealed class CasoUm : Command
{
    internal sealed class Processador : ICommandHandler<CasoUm>
    {
        public Task<ResponseResult> Handle(CasoUm request, CancellationToken cancellationToken) =>
            Task.FromResult(ResponseResult.NoContent());
    }
}

public sealed class CasoDois : Command
{
    internal sealed class Handler : ICommandHandler<CasoUm>
    {
        public Task<ResponseResult> Handle(CasoUm request, CancellationToken cancellationToken) =>
            Task.FromResult(ResponseResult.NoContent());
    }
}

public sealed class HandlerSolto : ICommandHandler<CasoUm>
{
    public Task<ResponseResult> Handle(CasoUm request, CancellationToken cancellationToken) =>
        Task.FromResult(ResponseResult.NoContent());
}

public sealed class AgregadorDeCasos : ICommandHandler<CasoUm>, ICommandHandler<CasoDois>
{
    public Task<ResponseResult> Handle(CasoUm request, CancellationToken cancellationToken) =>
        Task.FromResult(ResponseResult.NoContent());

    public Task<ResponseResult> Handle(CasoDois request, CancellationToken cancellationToken) =>
        Task.FromResult(ResponseResult.NoContent());
}

public sealed class CasoCommandHandler;

public sealed class CasoQueryHandler;

public sealed class CasoQueries;
