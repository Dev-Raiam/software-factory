using Irrigacao.Api.Infra.Integrations.Automacao;

namespace Irrigacao.Integracao.Tests.Integrations.Fakes;

public sealed class FakeAutomacaoGateway : IAutomacaoGateway
{
    public ConsultaSituacaoAutomacao Resultado { get; set; } =
        ConsultaSituacaoAutomacao.Indisponivel;

    public Task<ConsultaSituacaoAutomacao> ObterSituacaoAsync(
        Guid contaId,
        Guid irrigacaoId,
        CancellationToken cancellationToken
    ) => Task.FromResult(Resultado);
}
