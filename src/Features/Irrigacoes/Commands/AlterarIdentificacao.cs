using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Irrigacao.Api.Features.Irrigacoes.Response;
using Irrigacao.Api.Infra.Data;
using Irrigacao.Api.Infra.Mediator;
using Irrigacao.Api.Infra.Results;
using Microsoft.EntityFrameworkCore;
using AgregadoIrrigacao = Irrigacao.Api.Domain.Entities.Irrigacao.Irrigacao;
using IdentificacaoDaIrrigacao = Irrigacao.Api.Domain.Entities.Irrigacao.Identificacao;

namespace Irrigacao.Api.Features.Irrigacoes;

public sealed class AlterarIdentificacao : Command
{
    public const string NaoEncontradaMessage = ObterIrrigacao.NaoEncontradaMessage;

    public const string IdentificacaoEmUsoMessage = AdicionarIrrigacao.IdentificacaoEmUsoMessage;

    [JsonIgnore]
    public Guid IrrigacaoId { get; init; }

    [Required(ErrorMessage = IdentificacaoDaIrrigacao.ObrigatoriaMessage)]
    public string Identificacao { get; init; } = string.Empty;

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
        TimeProvider timeProvider
    ) : CommandHandler, ICommandHandler<AlterarIdentificacao>
    {
        private const string Tag =
            $"{nameof(Domain.Entities.Irrigacao.Irrigacao)}.{nameof(AlterarIdentificacao)}";

        public async Task<ResponseResult> Handle(
            AlterarIdentificacao request,
            CancellationToken cancellationToken
        )
        {
            var irrigacoes = unitOfWork.Context.Set<AgregadoIrrigacao>();

            var irrigacao = await irrigacoes
                .TagWith(Tag)
                .SingleOrDefaultAsync(
                    irrigacao => irrigacao.IdPublico == request.IrrigacaoId,
                    cancellationToken
                );
            if (irrigacao is null)
            {
                return ResponseResult.NotFound(NaoEncontradaMessage);
            }

            var novaIdentificacao = IdentificacaoDaIrrigacao.Criar(request.Identificacao);
            if (
                string.Equals(
                    novaIdentificacao.Valor,
                    irrigacao.Identificacao.Valor,
                    StringComparison.Ordinal
                )
            )
            {
                return ResponseResult.Ok(ResumoDe(irrigacao));
            }

            var identificacaoEmUso = await irrigacoes
                .TagWith($"{Tag}.IdentificacaoEmUso")
                .AnyAsync(
                    outra =>
                        outra.IdPublico != request.IrrigacaoId
                        && outra.ChaveComparacao == novaIdentificacao.ChaveComparacao,
                    cancellationToken
                );
            if (identificacaoEmUso)
            {
                return ResponseResult.Conflict(IdentificacaoEmUsoMessage);
            }

            irrigacao.AlterarIdentificacao(novaIdentificacao, timeProvider.GetUtcNow());
            await Commit(unitOfWork, cancellationToken);

            return ResponseResult.Ok(ResumoDe(irrigacao));
        }

        private static Resumo ResumoDe(AgregadoIrrigacao irrigacao) =>
            new(
                irrigacao.IdPublico,
                irrigacao.Identificacao.Valor,
                irrigacao.EstadoCadastral,
                irrigacao.UltimaMovimentacao
            );
    }
}
