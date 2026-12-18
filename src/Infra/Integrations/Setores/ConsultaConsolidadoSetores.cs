namespace Irrigacao.Api.Infra.Integrations.Setores;

public sealed class ConsultaConsolidadoSetores
{
    private ConsultaConsolidadoSetores(ConsolidadoSetores? consolidado) =>
        Consolidado = consolidado;

    public static ConsultaConsolidadoSetores Indisponivel { get; } = new(null);

    public ConsolidadoSetores? Consolidado { get; }

    public bool Disponivel => Consolidado is not null;

    public static ConsultaConsolidadoSetores Obtido(ConsolidadoSetores consolidado) =>
        new(consolidado);
}
