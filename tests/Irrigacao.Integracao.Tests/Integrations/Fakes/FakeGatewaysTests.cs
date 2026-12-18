using Irrigacao.Api.Infra.Integrations;
using Irrigacao.Api.Infra.Integrations.Automacao;
using Irrigacao.Api.Infra.Integrations.Setores;

namespace Irrigacao.Integracao.Tests.Integrations.Fakes;

public sealed class FakeGatewaysTests
{
    [Fact]
    public async Task Fakes_sem_configuracao_devolvem_indisponivel_e_nao_verificado()
    {
        var irrigacaoId = Guid.NewGuid();

        var situacao = await new FakeAutomacaoGateway().ObterSituacaoAsync(
            Guid.NewGuid(),
            irrigacaoId,
            CancellationToken.None
        );
        var retencao = await new FakeFiltrosRetencaoGateway().VerificarVinculosAsync(
            Guid.NewGuid(),
            irrigacaoId,
            CancellationToken.None
        );
        var seguranca = await new FakeFiltrosSegurancaGateway().VerificarVinculosAsync(
            Guid.NewGuid(),
            irrigacaoId,
            CancellationToken.None
        );
        var consolidados = await new FakeSetoresGateway().ObterConsolidadosAsync(
            Guid.NewGuid(),
            [irrigacaoId],
            CancellationToken.None
        );

        Assert.Same(ConsultaSituacaoAutomacao.Indisponivel, situacao);
        Assert.Equal(VerificacaoVinculos.NaoVerificado, retencao);
        Assert.Equal(VerificacaoVinculos.NaoVerificado, seguranca);
        Assert.Same(ConsultaConsolidadoSetores.Indisponivel, consolidados[irrigacaoId]);
    }

    [Fact]
    public async Task Fake_de_setores_devolve_o_consolidado_configurado_por_irrigacao()
    {
        var irrigacaoId = Guid.NewGuid();
        var fake = new FakeSetoresGateway();
        fake.Consolidados[irrigacaoId] = ConsultaConsolidadoSetores.Obtido(
            new ConsolidadoSetores(["Gotejamento"], 2, 12.345m, 3.1m)
        );

        var consulta = await fake.ObterConsolidadoAsync(
            Guid.NewGuid(),
            irrigacaoId,
            CancellationToken.None
        );

        Assert.Equal(12.345m, consulta.Consolidado!.VazaoTrabalho);
    }
}
