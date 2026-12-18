namespace Irrigacao.Api.Infra.Integrations.FiltrosSeguranca;

public interface IFiltrosSegurancaGateway
{
    Task<VerificacaoVinculos> VerificarVinculosAsync(
        Guid contaId,
        Guid irrigacaoId,
        CancellationToken cancellationToken
    );
}
