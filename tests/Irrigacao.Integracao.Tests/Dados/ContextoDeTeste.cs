using Irrigacao.Api.Infra.Data;
using Irrigacao.Api.Infra.Tenancy;
using Microsoft.EntityFrameworkCore;

namespace Irrigacao.Integracao.Tests.Dados;

public sealed class ContextoDeTeste(DbContextOptions options, ICurrentTenant currentTenant)
    : IrrigacaoDbContext(options, currentTenant)
{
    public const string IndiceUnicoDoNome = "IX_RegistrosDeAmostra_ContaId_Nome";
    public const string ChaveEstrangeiraDoPai = "FK_Filhos_Pais_PaiId";

    protected override void ApplyMappings(ModelBuilder modelBuilder)
    {
        base.ApplyMappings(modelBuilder);

        modelBuilder.Entity<RegistroDeAmostra>(registro =>
        {
            registro.ToTable("RegistrosDeAmostra");
            registro.Property(r => r.Id).ValueGeneratedNever();
            registro.Property(r => r.Nome).HasMaxLength(100);
            registro
                .HasIndex(r => new { r.ContaId, r.Nome })
                .IsUnique()
                .HasDatabaseName(IndiceUnicoDoNome);
        });

        modelBuilder.Entity<Pai>(pai =>
        {
            pai.ToTable("Pais");
            pai.Property(p => p.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<Filho>(filho =>
        {
            filho.ToTable("Filhos");
            filho.Property(f => f.Id).ValueGeneratedNever();
            filho
                .HasOne<Pai>()
                .WithMany()
                .HasForeignKey(f => f.PaiId)
                .HasConstraintName(ChaveEstrangeiraDoPai)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
