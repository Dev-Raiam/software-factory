using Irrigacao.Arquitetura.Tests.Fixtures.Respostas;

namespace Irrigacao.Arquitetura.Tests;

public sealed class ResponseModelLocationDetectorTests
{
    [Fact]
    public void Modelos_em_response_e_problem_details_sao_validos()
    {
        Assert.Empty(ResponseModelLocationDetector.FindViolations([typeof(ValidoController)]));
    }

    [Theory]
    [InlineData(typeof(ModeloDiretoController))]
    [InlineData(typeof(ColecaoController))]
    [InlineData(typeof(ArrayController))]
    [InlineData(typeof(NivelDeClasseController))]
    public void Modelo_de_resposta_fora_de_response_e_reportado(Type controller)
    {
        Assert.Equal(
            [new ResponseModelViolation(controller, typeof(ModeloForaDeResponse))],
            ResponseModelLocationDetector.FindViolations([controller])
        );
    }
}
