namespace Irrigacao.Api.Infra.Integrations.Setores;

public interface ISetoresGateway
{
    Task<VerificacaoVinculos> VerificarVinculosAsync(
        Guid contaId,
        Guid irrigacaoId,
        CancellationToken cancellationToken
    );

    Task<ConsultaConsolidadoSetores> ObterConsolidadoAsync(
        Guid contaId,
        Guid irrigacaoId,
        CancellationToken cancellationToken
    );

    Task<IReadOnlyDictionary<Guid, ConsultaConsolidadoSetores>> ObterConsolidadosAsync(
        Guid contaId,
        IReadOnlyCollection<Guid> irrigacaoIds,
        CancellationToken cancellationToken
    );
}
