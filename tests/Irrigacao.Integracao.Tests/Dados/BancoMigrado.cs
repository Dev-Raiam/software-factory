using Irrigacao.Api.Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace Irrigacao.Integracao.Tests.Dados;

public sealed class BancoMigrado : BancoDeTestes
{
    public IrrigacaoDbContext CriarContextoDaConta(Guid contaId) =>
        new(
            new DbContextOptionsBuilder<IrrigacaoDbContext>()
                .UseSqlServer(ConnectionString)
                .Options,
            new ContaFixa(contaId)
        );

    protected override async Task CriarEsquema()
    {
        await using var contexto = CriarContextoDoServico();
        await contexto.Database.MigrateAsync();
    }
}
