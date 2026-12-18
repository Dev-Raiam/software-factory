using System.Linq.Expressions;
using Irrigacao.Api.Domain.Entities.Irrigacao;
using AgregadoIrrigacao = Irrigacao.Api.Domain.Entities.Irrigacao.Irrigacao;

namespace Irrigacao.Api.Features.Irrigacoes;

internal static class IrrigacoesProjections
{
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
