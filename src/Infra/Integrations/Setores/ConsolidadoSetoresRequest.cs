namespace Irrigacao.Api.Infra.Integrations.Setores;

internal sealed class ConsolidadoSetoresRequest
{
    public required IReadOnlyList<Guid> IrrigacaoIds { get; init; }
}
