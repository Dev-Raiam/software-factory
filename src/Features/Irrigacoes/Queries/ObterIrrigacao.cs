using Irrigacao.Api.Domain.Entities.Irrigacao;
using Irrigacao.Api.Features.Irrigacoes.Response;
using Irrigacao.Api.Infra.Data;
using Irrigacao.Api.Infra.Integrations.Automacao;
using Irrigacao.Api.Infra.Mediator;
using Irrigacao.Api.Infra.Results;
using Irrigacao.Api.Infra.Tenancy;
using Microsoft.EntityFrameworkCore;
using AgregadoIrrigacao = Irrigacao.Api.Domain.Entities.Irrigacao.Irrigacao;

namespace Irrigacao.Api.Features.Irrigacoes;

public sealed class ObterIrrigacao : Query
{
    public const string NaoEncontradaMessage = "Irrigação não encontrada.";

    public Guid IrrigacaoId { get; init; }

    internal sealed class Handler(
        IUnitOfWork<IrrigacaoDbContext> unitOfWork,
        IAutomacaoGateway automacaoGateway,
        ICurrentTenant currentTenant
    ) : QueryHandler, IQueryHandler<ObterIrrigacao>
    {
        private static readonly Acao SempreHabilitada = new(Disponivel: true, Habilitada: true);
        private static readonly Acao NaoDisponivel = new(Disponivel: false, Habilitada: false);

        public async Task<ResponseResult> Handle(
            ObterIrrigacao request,
            CancellationToken cancellationToken
        )
        {
            var cadastro = await unitOfWork
                .Context.Set<AgregadoIrrigacao>()
                .AsNoTracking()
                .TagWith($"{nameof(Irrigacao)}.{nameof(ObterIrrigacao)}")
                .Where(irrigacao => irrigacao.IdPublico == request.IrrigacaoId)
                .Select(IrrigacoesProjections.ToCadastro)
                .SingleOrDefaultAsync(cancellationToken);

            if (cadastro is null || currentTenant.ContaId is not { } contaId)
            {
                return ResponseResult.NotFound(NaoEncontradaMessage);
            }

            var automacao = await automacaoGateway.ObterSituacaoAsync(
                contaId,
                cadastro.IdPublico,
                cancellationToken
            );

            return ResponseResult.Ok(
                new Detalhes(
                    cadastro.IdPublico,
                    cadastro.Identificacao.Valor,
                    cadastro.EstadoCadastral.ToString(),
                    automacao.Situacao?.ToString()
                        ?? nameof(ConsultaSituacaoAutomacao.Indisponivel),
                    new Acoes(
                        AlterarIdentificacao: SempreHabilitada,
                        Remover: SempreHabilitada,
                        Arquivar: Arquivar(cadastro.EstadoCadastral, automacao.Situacao),
                        Restaurar: Restaurar(cadastro.EstadoCadastral)
                    )
                )
            );
        }

        private static Acao Arquivar(EstadoCadastral estado, SituacaoAutomacao? situacao) =>
            estado == EstadoCadastral.Ativa
                ? new Acao(
                    Disponivel: true,
                    Habilitada: situacao
                        is SituacaoAutomacao.NaoCredenciada
                            or SituacaoAutomacao.Descredenciada
                )
                : NaoDisponivel;

        private static Acao Restaurar(EstadoCadastral estado) =>
            estado == EstadoCadastral.Arquivada ? SempreHabilitada : NaoDisponivel;
    }
}
