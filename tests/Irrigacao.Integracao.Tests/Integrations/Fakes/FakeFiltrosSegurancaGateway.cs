using Irrigacao.Api.Infra.Integrations;
using Irrigacao.Api.Infra.Integrations.FiltrosSeguranca;

namespace Irrigacao.Integracao.Tests.Integrations.Fakes;

public sealed class FakeFiltrosSegurancaGateway : IFiltrosSegurancaGateway
{
    public VerificacaoVinculos Resultado { get; set; } = VerificacaoVinculos.NaoVerificado;

    public Task<VerificacaoVinculos> VerificarVinculosAsync(
        Guid contaId,
        Guid irrigacaoId,
        CancellationToken cancellationToken
    ) => Task.FromResult(Resultado);
}
