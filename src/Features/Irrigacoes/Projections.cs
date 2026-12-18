using System.Linq.Expressions;
using Irrigacao.Api.Domain.Entities.Irrigacao;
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

    public static Expression<Func<AgregadoIrrigacao, Cadastro>> ToCadastro =>
        irrigacao => new Cadastro(
            irrigacao.IdPublico,
            irrigacao.Identificacao,
            irrigacao.EstadoCadastral
        );

    internal sealed record Cadastro(
        Guid IdPublico,
        Identificacao Identificacao,
        EstadoCadastral EstadoCadastral
    );
}
