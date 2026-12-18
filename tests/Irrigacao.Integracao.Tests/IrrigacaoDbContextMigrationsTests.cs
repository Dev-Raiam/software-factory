using Irrigacao.Api.Infra.Data.Mappings;
using Irrigacao.Integracao.Tests.Dados;
using Microsoft.EntityFrameworkCore;

namespace Irrigacao.Integracao.Tests;

public sealed class IrrigacaoDbContextMigrationsTests(BancoSemEsquema banco)
    : IClassFixture<BancoSemEsquema>
{
    [Fact]
    public async Task Migracoes_em_banco_vazio_criam_o_outbox_sem_mudancas_pendentes_no_modelo()
    {
        await using var contexto = banco.CriarContextoDoServico();

        await contexto.Database.MigrateAsync();

        var tabelas = await contexto
            .Database.SqlQuery<string>(
                $"SELECT TABLE_SCHEMA + '.' + TABLE_NAME AS Value FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE' AND TABLE_NAME <> '__EFMigrationsHistory'"
            )
            .ToListAsync();
        Assert.Equal([$"{OutboxMessageMapping.Schema}.{OutboxMessageMapping.TableName}"], tabelas);
        Assert.Single(
            await contexto.Database.GetAppliedMigrationsAsync(),
            m => m.EndsWith("_Inicial", StringComparison.Ordinal)
        );
        Assert.False(contexto.Database.HasPendingModelChanges());
    }
}
