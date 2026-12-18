using Irrigacao.Api.Infra.Mediator;
using Irrigacao.Api.Infra.Results;
using Irrigacao.Integracao.Tests.Dados;
using Irrigacao.Integracao.Tests.Features.RegistroDeAmostra.Response;
using Microsoft.EntityFrameworkCore;

namespace Irrigacao.Integracao.Tests.Features.RegistroDeAmostra;

public sealed class ObterRegistrosDeAmostra : QueryFilter
{
    public Guid? ContaId { get; init; }

    internal sealed class Handler(ContextoDeTeste contexto)
        : QueryHandler,
            IQueryHandler<ObterRegistrosDeAmostra>
    {
        public async Task<ResponseResult> Handle(
            ObterRegistrosDeAmostra request,
            CancellationToken cancellationToken
        ) =>
            ResponseResult.Ok(
                await contexto
                    .Set<Dados.RegistroDeAmostra>()
                    .AsNoTracking()
                    .OrderBy(registro => registro.Nome)
                    .Skip(request.Skip())
                    .Take(request.Take())
                    .Select(registro => new Resumo(registro.Id, registro.ContaId, registro.Nome))
                    .ToListAsync(cancellationToken)
            );
    }
}
