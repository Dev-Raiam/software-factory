using Irrigacao.Api.Infra.Integrations;
using Irrigacao.Api.Infra.Integrations.FiltrosRetencao;

namespace Irrigacao.Integracao.Tests.Integrations.Fakes;

public sealed class FakeFiltrosRetencaoGateway : IFiltrosRetencaoGateway
{
    public VerificacaoVinculos Resultado { get; set; } = VerificacaoVinculos.NaoVerificado;

    public Task<VerificacaoVinculos> VerificarVinculosAsync(
        Guid contaId,
        Guid irrigacaoId,
        CancellationToken cancellationToken
    ) => Task.FromResult(Resultado);
}
