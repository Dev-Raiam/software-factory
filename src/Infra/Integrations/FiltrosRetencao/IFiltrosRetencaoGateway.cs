namespace Irrigacao.Api.Infra.Integrations.FiltrosRetencao;

public interface IFiltrosRetencaoGateway
{
    Task<VerificacaoVinculos> VerificarVinculosAsync(
        Guid contaId,
        Guid irrigacaoId,
        CancellationToken cancellationToken
    );
}
