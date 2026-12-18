namespace Irrigacao.Api.Infra.Integrations.Automacao;

public interface IAutomacaoGateway
{
    Task<ConsultaSituacaoAutomacao> ObterSituacaoAsync(
        Guid contaId,
        Guid irrigacaoId,
        CancellationToken cancellationToken
    );
}
