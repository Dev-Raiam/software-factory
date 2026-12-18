using System.ComponentModel.DataAnnotations;
using Irrigacao.Api.Domain.Events;
using Irrigacao.Api.Features.Irrigacoes.Response;
using Irrigacao.Api.Infra.Data;
using Irrigacao.Api.Infra.Mediator;
using Irrigacao.Api.Infra.Results;
using Irrigacao.Api.Infra.Security;
using Microsoft.EntityFrameworkCore;
using AgregadoIrrigacao = Irrigacao.Api.Domain.Entities.Irrigacao.Irrigacao;
using IdentificacaoDaIrrigacao = Irrigacao.Api.Domain.Entities.Irrigacao.Identificacao;

namespace Irrigacao.Api.Features.Irrigacoes;

public sealed class AdicionarIrrigacao : Command
{
    public const string IdentificacaoEmUsoMessage =
        "Já existe uma irrigação com esta identificação na conta.";

    [Required(ErrorMessage = IdentificacaoDaIrrigacao.ObrigatoriaMessage)]
    public string Identificacao { get; init; } = string.Empty;

    [Range(1, 10, ErrorMessage = "A quantidade de filtros de retenção deve estar entre 1 e 10.")]
    public int QuantidadeFiltrosRetencao { get; init; } = 1;

    [Range(0, 10, ErrorMessage = "A quantidade de filtros de segurança deve estar entre 0 e 10.")]
    public int QuantidadeFiltrosSeguranca { get; init; }

    [Range(1, 99, ErrorMessage = "A quantidade de setores deve estar entre 1 e 99.")]
    public int QuantidadeSetores { get; init; } = 1;

    public override IEnumerable<ValidationResult> Validate()
    {
        if (ErroDaIdentificacao() is { } erro)
        {
            yield return new ValidationResult(erro, [nameof(Identificacao)]);
        }
    }

    private string? ErroDaIdentificacao()
    {
        try
        {
            IdentificacaoDaIrrigacao.Criar(Identificacao);
            return null;
        }
        catch (ArgumentException excecao)
        {
            return excecao.Message;
        }
    }

    internal sealed class Handler(
        IUnitOfWork<IrrigacaoDbContext> unitOfWork,
        TimeProvider timeProvider,
        IUser user
    ) : CommandHandler, ICommandHandler<AdicionarIrrigacao>
    {
        public async Task<ResponseResult> Handle(
            AdicionarIrrigacao request,
            CancellationToken cancellationToken
        )
        {
            var identificacao = IdentificacaoDaIrrigacao.Criar(request.Identificacao);

            var identificacaoEmUso = await unitOfWork
                .Context.Set<AgregadoIrrigacao>()
                .TagWith(
                    $"{nameof(Domain.Entities.Irrigacao.Irrigacao)}.{nameof(AdicionarIrrigacao)}"
                )
                .AnyAsync(
                    irrigacao => irrigacao.ChaveComparacao == identificacao.ChaveComparacao,
                    cancellationToken
                );
            if (identificacaoEmUso)
            {
                return ResponseResult.Conflict(IdentificacaoEmUsoMessage);
            }

            var agora = timeProvider.GetUtcNow();
            var irrigacao = AgregadoIrrigacao.Criar(identificacao, agora);
            unitOfWork.Context.Add(irrigacao);

            var contaId =
                user.ContaId
                ?? throw new InvalidOperationException(
                    TenantSaveChangesInterceptor.NoCurrentTenantMessage
                );
            SolicitarCriacoes(request, irrigacao.IdPublico, contaId, agora);

            await Commit(unitOfWork, cancellationToken);

            return ResponseResult.Created(
                $"/v1/irrigacoes/{irrigacao.IdPublico}",
                new Resumo(
                    irrigacao.IdPublico,
                    irrigacao.Identificacao.Valor,
                    irrigacao.EstadoCadastral,
                    irrigacao.UltimaMovimentacao
                )
            );
        }

        private void SolicitarCriacoes(
            AdicionarIrrigacao request,
            Guid irrigacaoId,
            Guid contaId,
            DateTimeOffset agora
        )
        {
            if (request.QuantidadeSetores > 0)
            {
                AddEvent(
                    new SolicitacaoCriacaoSetores(agora)
                    {
                        IrrigacaoId = irrigacaoId,
                        ContaId = contaId,
                        Quantidade = request.QuantidadeSetores,
                    }
                );
            }

            if (request.QuantidadeFiltrosRetencao > 0)
            {
                AddEvent(
                    new SolicitacaoCriacaoFiltrosRetencao(agora)
                    {
                        IrrigacaoId = irrigacaoId,
                        ContaId = contaId,
                        Quantidade = request.QuantidadeFiltrosRetencao,
                    }
                );
            }

            if (request.QuantidadeFiltrosSeguranca > 0)
            {
                AddEvent(
                    new SolicitacaoCriacaoFiltrosSeguranca(agora)
                    {
                        IrrigacaoId = irrigacaoId,
                        ContaId = contaId,
                        Quantidade = request.QuantidadeFiltrosSeguranca,
                    }
                );
            }
        }
    }
}
