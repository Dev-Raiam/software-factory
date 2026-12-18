using System.ComponentModel.DataAnnotations;
using Irrigacao.Api.Domain.Entities.Irrigacao;
using Irrigacao.Api.Infra.Data;
using Irrigacao.Api.Infra.Mediator;
using Irrigacao.Api.Infra.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AgregadoIrrigacao = Irrigacao.Api.Domain.Entities.Irrigacao.Irrigacao;

namespace Irrigacao.Api.Features.Irrigacoes;

public sealed class ObterIrrigacoes : QueryFilter
{
    public const string Recentes = "recentes";
    public const string Ativas = "ativas";
    public const string Arquivadas = "arquivadas";
    public const string Todas = "todas";
    public const string IdentificacaoAsc = "identificacao-asc";
    public const string IdentificacaoDesc = "identificacao-desc";
    public const string MovimentacaoDesc = "movimentacao-desc";
    public const string MovimentacaoAsc = "movimentacao-asc";
    public const string AgrupamentoInvalidoMessage =
        "O agrupamento deve ser recentes, ativas, arquivadas ou todas.";
    public const string OrdenacaoInvalidaMessage =
        "A ordenação deve ser identificacao-asc, identificacao-desc, movimentacao-desc ou movimentacao-asc.";
    public const string TermoPesquisaLongoMessage =
        "O termo de pesquisa pode ter até 400 caracteres.";

    [FromQuery(Name = "agrupamento")]
    [AllowedValues(Recentes, Ativas, Arquivadas, Todas, ErrorMessage = AgrupamentoInvalidoMessage)]
    public string Agrupamento { get; init; } = Recentes;

    [FromQuery(Name = "ordenacao")]
    [AllowedValues(
        IdentificacaoAsc,
        IdentificacaoDesc,
        MovimentacaoDesc,
        MovimentacaoAsc,
        ErrorMessage = OrdenacaoInvalidaMessage
    )]
    public string Ordenacao { get; init; } = IdentificacaoAsc;

    [FromQuery(Name = "termo")]
    [StringLength(Identificacao.TamanhoMaximoArmazenado, ErrorMessage = TermoPesquisaLongoMessage)]
    public string? TermoPesquisa { get; init; }

    internal sealed class Handler(IUnitOfWork<IrrigacaoDbContext> unitOfWork)
        : QueryHandler,
            IQueryHandler<ObterIrrigacoes>
    {
        public async Task<ResponseResult> Handle(
            ObterIrrigacoes request,
            CancellationToken cancellationToken
        )
        {
            var consulta = unitOfWork
                .Context.Set<AgregadoIrrigacao>()
                .AsNoTracking()
                .TagWith(
                    $"{nameof(Domain.Entities.Irrigacao.Irrigacao)}.{nameof(ObterIrrigacoes)}"
                );

            consulta = request.Agrupamento switch
            {
                Ativas => consulta.Where(irrigacao =>
                    irrigacao.EstadoCadastral == EstadoCadastral.Ativa
                ),
                Arquivadas => consulta.Where(irrigacao =>
                    irrigacao.EstadoCadastral == EstadoCadastral.Arquivada
                ),
                _ => consulta,
            };

            if (!string.IsNullOrWhiteSpace(request.TermoPesquisa))
            {
                var chave = Identificacao.ChaveDe(request.TermoPesquisa.Trim());
                consulta = consulta.Where(irrigacao => irrigacao.ChaveComparacao.Contains(chave));
            }

            var listagem = await Ordenar(consulta, request)
                .Skip(request.Skip())
                .Take(request.Take())
                .Select(IrrigacoesProjections.Listagem)
                .ToListAsync(cancellationToken);

            return ResponseResult.Ok(listagem);
        }

        private static IQueryable<AgregadoIrrigacao> Ordenar(
            IQueryable<AgregadoIrrigacao> consulta,
            ObterIrrigacoes request
        ) =>
            (request.Agrupamento == Recentes ? MovimentacaoDesc : request.Ordenacao) switch
            {
                IdentificacaoDesc => consulta.OrderByDescending(irrigacao =>
                    irrigacao.ChaveComparacao
                ),
                MovimentacaoDesc => consulta
                    .OrderByDescending(irrigacao => irrigacao.UltimaMovimentacao)
                    .ThenBy(irrigacao => irrigacao.ChaveComparacao),
                MovimentacaoAsc => consulta
                    .OrderBy(irrigacao => irrigacao.UltimaMovimentacao)
                    .ThenBy(irrigacao => irrigacao.ChaveComparacao),
                _ => consulta.OrderBy(irrigacao => irrigacao.ChaveComparacao),
            };
    }
}
