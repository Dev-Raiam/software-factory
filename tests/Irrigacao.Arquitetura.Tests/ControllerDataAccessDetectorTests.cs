using Irrigacao.Api.Infra.Data;
using Irrigacao.Arquitetura.Tests.Fixtures.Controllers;

namespace Irrigacao.Arquitetura.Tests;

public sealed class ControllerDataAccessDetectorTests
{
    [Fact]
    public void Controller_que_so_usa_o_mediator_e_valido()
    {
        Assert.Empty(ControllerDataAccessDetector.FindViolations([typeof(SoMediatorController)]));
    }

    [Theory]
    [InlineData(typeof(ComContextoController), typeof(IrrigacaoDbContext))]
    [InlineData(typeof(ContextoNaAcaoController), typeof(IrrigacaoDbContext))]
    [InlineData(typeof(ComUnidadeDeTrabalhoController), typeof(IUnitOfWork<IrrigacaoDbContext>))]
    public void Controller_que_usa_o_contexto_de_dados_e_reportado(Type controller, Type dataType)
    {
        Assert.Contains(
            new ControllerDataAccessViolation(controller, dataType),
            ControllerDataAccessDetector.FindViolations([controller])
        );
    }
}
