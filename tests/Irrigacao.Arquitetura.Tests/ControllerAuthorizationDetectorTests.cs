using Irrigacao.Arquitetura.Tests.Fixtures.Autorizacao;

namespace Irrigacao.Arquitetura.Tests;

public sealed class ControllerAuthorizationDetectorTests
{
    [Theory]
    [InlineData(typeof(SemPoliticaController))]
    [InlineData(typeof(AutorizadoSemPoliticaController))]
    public void Acao_sem_politica_e_reportada(Type controller)
    {
        Assert.Equal(
            [new ControllerAuthorizationViolation(controller, "Obter")],
            ControllerAuthorizationDetector.FindViolations([controller])
        );
    }

    [Theory]
    [InlineData(typeof(ComPoliticaController))]
    [InlineData(typeof(PoliticaNaAcaoController))]
    [InlineData(typeof(AnonimoController))]
    public void Acao_com_politica_ou_anonima_nao_e_reportada(Type controller)
    {
        Assert.Empty(ControllerAuthorizationDetector.FindViolations([controller]));
    }
}
