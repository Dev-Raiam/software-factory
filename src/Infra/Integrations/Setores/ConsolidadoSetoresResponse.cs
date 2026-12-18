namespace Irrigacao.Api.Infra.Integrations.Setores;

internal sealed class ConsolidadoSetoresResponse
{
    public IReadOnlyList<ItemResponse?>? Itens { get; init; }

    public IReadOnlyDictionary<Guid, ConsultaConsolidadoSetores> ToConsultasPorIrrigacao() =>
        (Itens ?? [])
            .OfType<ItemResponse>()
            .Where(item => item.IrrigacaoId.HasValue)
            .GroupBy(item => item.IrrigacaoId!.Value)
            .ToDictionary(group => group.Key, group => group.First().ToConsulta());

    internal sealed class ItemResponse
    {
        public Guid? IrrigacaoId { get; init; }

        public IReadOnlyList<string?>? MetodosIrrigacao { get; init; }

        public int? SetoresAtivos { get; init; }

        public decimal? VazaoTrabalho { get; init; }

        public decimal? PressaoTrabalho { get; init; }

        public ConsultaConsolidadoSetores ToConsulta()
        {
            if (
                MetodosIrrigacao is null
                || MetodosIrrigacao.Any(metodo => metodo is null)
                || SetoresAtivos is not >= 0
            )
            {
                return ConsultaConsolidadoSetores.Indisponivel;
            }

            return ConsultaConsolidadoSetores.Obtido(
                new ConsolidadoSetores(
                    [.. MetodosIrrigacao.OfType<string>().Distinct(StringComparer.Ordinal)],
                    SetoresAtivos.Value,
                    VazaoTrabalho,
                    PressaoTrabalho
                )
            );
        }
    }
}
