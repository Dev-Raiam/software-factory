using Irrigacao.Api.Domain.Entities.Irrigacao;
using Irrigacao.Api.Infra.Data.Mappings;
using Irrigacao.Integracao.Tests.Dados;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using AgregadoIrrigacao = Irrigacao.Api.Domain.Entities.Irrigacao.Irrigacao;

namespace Irrigacao.Integracao.Tests;

public sealed class IrrigacaoMappingTests(BancoDeTestes banco) : IClassFixture<BancoDeTestes>
{
    [Fact]
    public async Task Identificacao_igual_sem_caixa_e_acentos_na_mesma_conta_viola_o_indice_unico()
    {
        var conta = Guid.NewGuid();
        await Incluir(conta, "Pivô Central");

        var falha = await Assert.ThrowsAsync<DbUpdateException>(() =>
            Incluir(conta, "pivo central")
        );

        var sql = Assert.IsType<SqlException>(falha.InnerException);
        Assert.Contains(sql.Number, new[] { 2601, 2627 });
        Assert.Contains(IrrigacaoMapping.IndiceUnicoIdentificacao, sql.Message);
    }

    [Fact]
    public async Task Mesma_identificacao_em_contas_diferentes_e_aceita()
    {
        await Incluir(Guid.NewGuid(), "Pivô Central");
        await Incluir(Guid.NewGuid(), "pivo central");
    }

    private async Task Incluir(Guid conta, string identificacao)
    {
        await using var contexto = banco.CriarContexto(conta);
        contexto.Add(
            AgregadoIrrigacao.Criar(Identificacao.Criar(identificacao), DateTimeOffset.UtcNow)
        );
        await contexto.SaveChangesAsync();
    }
}
