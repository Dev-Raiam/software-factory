namespace Irrigacao.Api.Infra.Integrations.Automacao;

public sealed class ConsultaSituacaoAutomacao
{
    private ConsultaSituacaoAutomacao(SituacaoAutomacao? situacao) => Situacao = situacao;

    public static ConsultaSituacaoAutomacao Indisponivel { get; } = new(null);

    public SituacaoAutomacao? Situacao { get; }

    public bool Disponivel => Situacao.HasValue;

    public static ConsultaSituacaoAutomacao Obtida(SituacaoAutomacao situacao) => new(situacao);
}
