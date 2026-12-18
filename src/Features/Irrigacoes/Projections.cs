using System.Linq.Expressions;
using Irrigacao.Api.Features.Irrigacoes.Response;
using AgregadoIrrigacao = Irrigacao.Api.Domain.Entities.Irrigacao.Irrigacao;

namespace Irrigacao.Api.Features.Irrigacoes;

internal static class IrrigacoesProjections
{
    public static Expression<Func<AgregadoIrrigacao, Listagem>> Listagem { get; } =
        irrigacao => new Listagem(
            irrigacao.IdPublico,
            irrigacao.Identificacao.Valor,
            irrigacao.EstadoCadastral.ToString(),
            irrigacao.UltimaMovimentacao
        );

    public static Existencia MapToExistenciaResponse(this bool existe) => new(existe);
}
