using Irrigacao.Api.Infra.Data;
using Irrigacao.Api.Infra.Mediator;
using Irrigacao.Api.Infra.Results;
using Microsoft.EntityFrameworkCore;
using AgregadoIrrigacao = Irrigacao.Api.Domain.Entities.Irrigacao.Irrigacao;

namespace Irrigacao.Api.Features.Irrigacoes;

public sealed class ObterExistencia : Query
{
    internal sealed class Handler(IUnitOfWork<IrrigacaoDbContext> unitOfWork)
        : QueryHandler,
            IQueryHandler<ObterExistencia>
    {
        public async Task<ResponseResult> Handle(
            ObterExistencia request,
            CancellationToken cancellationToken
        )
        {
            var existe = await unitOfWork
                .Context.Set<AgregadoIrrigacao>()
                .AsNoTracking()
                .TagWith($"{nameof(Domain.Entities.Irrigacao.Irrigacao)}.{nameof(ObterExistencia)}")
                .AnyAsync(cancellationToken);

            return ResponseResult.Ok(existe.MapToExistenciaResponse());
        }
    }
}
