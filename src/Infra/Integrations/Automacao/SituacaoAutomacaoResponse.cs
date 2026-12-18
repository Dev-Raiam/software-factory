namespace Irrigacao.Api.Infra.Integrations.Automacao;

internal sealed class SituacaoAutomacaoResponse
{
    public string? Situacao { get; init; }

    public ConsultaSituacaoAutomacao ToConsulta() =>
        Situacao switch
        {
            "NaoCredenciada" => ConsultaSituacaoAutomacao.Obtida(SituacaoAutomacao.NaoCredenciada),
            "AguardandoCredenciamento" => ConsultaSituacaoAutomacao.Obtida(
                SituacaoAutomacao.AguardandoCredenciamento
            ),
            "Credenciada" => ConsultaSituacaoAutomacao.Obtida(SituacaoAutomacao.Credenciada),
            "Descredenciada" => ConsultaSituacaoAutomacao.Obtida(SituacaoAutomacao.Descredenciada),
            _ => ConsultaSituacaoAutomacao.Indisponivel,
        };
}
