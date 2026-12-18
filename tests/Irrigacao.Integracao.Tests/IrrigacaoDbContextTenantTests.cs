using Irrigacao.Api.Infra.Data;
using Irrigacao.Integracao.Tests.Dados;
using Microsoft.EntityFrameworkCore;

namespace Irrigacao.Integracao.Tests;

public sealed class IrrigacaoDbContextTenantTests(BancoDeTestes banco)
    : IClassFixture<BancoDeTestes>,
        IAsyncLifetime
{
    private readonly Guid contaA = Guid.NewGuid();
    private readonly Guid contaB = Guid.NewGuid();
    private RegistroDeAmostra registroDeA = null!;
    private RegistroDeAmostra registroDeB = null!;

    public async Task InitializeAsync()
    {
        registroDeA = await Incluir(contaA, "Registro de A");
        registroDeB = await Incluir(contaB, "Registro de B");
    }

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task Consulta_como_conta_a_nao_devolve_registros_da_conta_b()
    {
        await using var contexto = banco.CriarContexto(contaA);

        var registros = await contexto.Set<RegistroDeAmostra>().ToListAsync();

        Assert.Contains(registros, registro => registro.Id == registroDeA.Id);
        Assert.All(registros, registro => Assert.Equal(contaA, registro.ContaId));
        Assert.Null(
            await contexto.Set<RegistroDeAmostra>().FirstOrDefaultAsync(r => r.Id == registroDeB.Id)
        );
        Assert.Null(await contexto.Set<RegistroDeAmostra>().FindAsync(registroDeB.Id));
    }

    [Fact]
    public async Task Conta_a_nao_altera_registro_da_conta_b()
    {
        await using var contexto = banco.CriarContexto(contaA);
        var registro = await LerComoDono(registroDeB.Id, contaB);
        contexto.Attach(registro);
        registro.Renomear("Alterado por A");

        var falha = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            contexto.SaveChangesAsync()
        );

        Assert.Equal(TenantSaveChangesInterceptor.OtherTenantMessage, falha.Message);
        Assert.Equal("Registro de B", (await LerComoDono(registroDeB.Id, contaB)).Nome);
    }

    [Fact]
    public async Task Conta_a_nao_remove_registro_da_conta_b()
    {
        await using var contexto = banco.CriarContexto(contaA);
        contexto.Remove(await LerComoDono(registroDeB.Id, contaB));

        await Assert.ThrowsAsync<InvalidOperationException>(() => contexto.SaveChangesAsync());

        Assert.Equal(registroDeB.Id, (await LerComoDono(registroDeB.Id, contaB)).Id);
    }

    [Fact]
    public async Task Registro_de_b_anexado_com_a_conta_de_a_nao_e_alterado()
    {
        await using var contexto = banco.CriarContexto(contaA);
        var forjado = RegistroDeAmostra.Reconstruir(registroDeB.Id, contaA, "Registro de B");
        contexto.Attach(forjado);
        forjado.Renomear("Alterado por A");

        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => contexto.SaveChangesAsync());

        var original = await LerComoDono(registroDeB.Id, contaB);
        Assert.Equal("Registro de B", original.Nome);
        Assert.Equal(contaB, original.ContaId);
    }

    [Fact]
    public async Task Registro_de_b_anexado_com_a_conta_de_a_nao_e_removido()
    {
        await using var contexto = banco.CriarContexto(contaA);
        contexto.Remove(RegistroDeAmostra.Reconstruir(registroDeB.Id, contaA, "Registro de B"));

        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => contexto.SaveChangesAsync());

        Assert.Equal(registroDeB.Id, (await LerComoDono(registroDeB.Id, contaB)).Id);
    }

    [Fact]
    public async Task Inclusao_como_conta_a_grava_a_conta_de_a()
    {
        var registro = await Incluir(contaA, "Novo de A");

        Assert.Equal(contaA, (await LerComoDono(registro.Id, contaA)).ContaId);
    }

    [Fact]
    public async Task Inclusao_com_a_conta_de_b_como_conta_a_falha()
    {
        await using var contexto = banco.CriarContexto(contaA);
        var registro = RegistroDeAmostra.CriarNaConta(contaB, "Intruso");
        contexto.Add(registro);

        var falha = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            contexto.SaveChangesAsync()
        );

        Assert.Equal(TenantSaveChangesInterceptor.OtherTenantMessage, falha.Message);
        await using var dono = banco.CriarContexto(contaB);
        Assert.False(await dono.Set<RegistroDeAmostra>().AnyAsync(r => r.Id == registro.Id));
    }

    [Fact]
    public async Task Sem_conta_atual_consultas_nao_devolvem_registros_e_inclusao_falha()
    {
        await using var contexto = banco.CriarContexto(contaId: null);

        Assert.Empty(await contexto.Set<RegistroDeAmostra>().ToListAsync());

        contexto.Add(RegistroDeAmostra.Criar("Sem conta"));
        var falha = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            contexto.SaveChangesAsync()
        );
        Assert.Equal(TenantSaveChangesInterceptor.NoCurrentTenantMessage, falha.Message);
    }

    private async Task<RegistroDeAmostra> Incluir(Guid conta, string nome)
    {
        await using var contexto = banco.CriarContexto(conta);
        var registro = RegistroDeAmostra.Criar(nome);
        contexto.Add(registro);
        await contexto.SaveChangesAsync();
        return registro;
    }

    private async Task<RegistroDeAmostra> LerComoDono(Guid id, Guid conta)
    {
        await using var contexto = banco.CriarContexto(conta);
        return await contexto.Set<RegistroDeAmostra>().AsNoTracking().SingleAsync(r => r.Id == id);
    }
}
