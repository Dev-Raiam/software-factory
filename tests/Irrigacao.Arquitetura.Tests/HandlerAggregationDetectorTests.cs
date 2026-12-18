using Irrigacao.Arquitetura.Tests.Fixtures.Handlers;

namespace Irrigacao.Arquitetura.Tests;

public sealed class HandlerAggregationDetectorTests
{
    [Fact]
    public void Handlers_aninhados_do_proprio_caso_de_uso_sao_validos()
    {
        Assert.Empty(
            HandlerAggregationDetector.FindViolations([
                typeof(CriarValido),
                typeof(CriarValido.Handler),
                typeof(ObterValidos),
                typeof(ObterValidos.Handler),
            ])
        );
    }

    [Fact]
    public void Handler_de_mais_de_um_caso_de_uso_e_reportado()
    {
        AssertReported(typeof(AgregadorDeCasos), HandlerViolationKind.HandlesMoreThanOneRequest);
    }

    [Theory]
    [InlineData(typeof(CasoCommandHandler))]
    [InlineData(typeof(CasoQueryHandler))]
    [InlineData(typeof(CasoQueries))]
    public void Nome_de_classe_agregadora_fora_de_infra_e_reportado(Type type)
    {
        AssertReported(type, HandlerViolationKind.AggregatingName);
    }

    [Theory]
    [InlineData(typeof(HandlerSolto))]
    [InlineData(typeof(CasoUm.Processador))]
    [InlineData(typeof(CasoDois.Handler))]
    public void Handler_que_nao_e_o_handler_aninhado_do_seu_caso_de_uso_e_reportado(Type type)
    {
        AssertReported(type, HandlerViolationKind.NotNestedHandlerOfItsRequest);
    }

    private static void AssertReported(Type type, HandlerViolationKind kind) =>
        Assert.Contains(
            new HandlerViolation(type, kind),
            HandlerAggregationDetector.FindViolations([type])
        );
}
