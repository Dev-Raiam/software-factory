using Irrigacao.Api.Infra.Integrations;
using Irrigacao.Api.Infra.Integrations.Setores;

namespace Irrigacao.Integracao.Tests.Integrations.Fakes;

public sealed class FakeSetoresGateway : ISetoresGateway
{
    public VerificacaoVinculos Vinculos { get; set; } = VerificacaoVinculos.NaoVerificado;

    public Dictionary<Guid, ConsultaConsolidadoSetores> Consolidados { get; } = [];

    public Task<VerificacaoVinculos> VerificarVinculosAsync(
        Guid contaId,
        Guid irrigacaoId,
        CancellationToken cancellationToken
    ) => Task.FromResult(Vinculos);

    public Task<ConsultaConsolidadoSetores> ObterConsolidadoAsync(
        Guid contaId,
        Guid irrigacaoId,
        CancellationToken cancellationToken
    ) => Task.FromResult(Consolidado(irrigacaoId));

    public Task<IReadOnlyDictionary<Guid, ConsultaConsolidadoSetores>> ObterConsolidadosAsync(
        Guid contaId,
        IReadOnlyCollection<Guid> irrigacaoIds,
        CancellationToken cancellationToken
    ) =>
        Task.FromResult<IReadOnlyDictionary<Guid, ConsultaConsolidadoSetores>>(
            irrigacaoIds.Distinct().ToDictionary(id => id, Consolidado)
        );

    private ConsultaConsolidadoSetores Consolidado(Guid irrigacaoId) =>
        Consolidados.GetValueOrDefault(irrigacaoId, ConsultaConsolidadoSetores.Indisponivel);
}
