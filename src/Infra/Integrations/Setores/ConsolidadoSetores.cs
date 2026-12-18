namespace Irrigacao.Api.Infra.Integrations.Setores;

public sealed record ConsolidadoSetores(
    IReadOnlyList<string> MetodosIrrigacao,
    int SetoresAtivos,
    decimal? VazaoTrabalho,
    decimal? PressaoTrabalho
);
