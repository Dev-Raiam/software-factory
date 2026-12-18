using Irrigacao.Api.Infra.Events;

namespace Irrigacao.Api.Domain.Events;

public sealed class SolicitacaoCriacaoFiltrosRetencao(DateTimeOffset occurredAt)
    : IntegrationEvent(occurredAt)
{
    public const string NomeDoContrato = "EVT_IRR_SOLICITACAO_CRIACAO_FILTROS_RETENCAO";

    protected override string DeclaredContractName => NomeDoContrato;

    public required Guid IrrigacaoId { get; init; }

    public required Guid ContaId { get; init; }

    public required int Quantidade { get; init; }
}
