using Irrigacao.Api.Domain.Entities.Irrigacao;
using AgregadoIrrigacao = Irrigacao.Api.Domain.Entities.Irrigacao.Irrigacao;

namespace Irrigacao.Dominio.Tests;

public sealed class IrrigacaoTests
{
    [Fact]
    public void Arquivar_irrigacao_arquivada_e_recusado_sem_alterar_estado_nem_ultima_movimentacao()
    {
        var arquivadaEm = new DateTimeOffset(2026, 12, 18, 10, 0, 0, TimeSpan.FromHours(-3));
        var irrigacao = AgregadoIrrigacao.Criar(
            Identificacao.Criar("Pivô Central"),
            arquivadaEm.AddDays(-1)
        );
        irrigacao.Arquivar(arquivadaEm);

        Assert.Throws<InvalidOperationException>(() => irrigacao.Arquivar(arquivadaEm.AddHours(1)));

        Assert.Equal(EstadoCadastral.Arquivada, irrigacao.EstadoCadastral);
        Assert.Equal(arquivadaEm, irrigacao.UltimaMovimentacao);
        Assert.Equal(TimeSpan.Zero, irrigacao.UltimaMovimentacao.Offset);
    }
}
