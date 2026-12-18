using Irrigacao.Api.Domain.Entities.Irrigacao;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AgregadoIrrigacao = Irrigacao.Api.Domain.Entities.Irrigacao.Irrigacao;

namespace Irrigacao.Api.Infra.Data.Mappings;

public sealed class IrrigacaoMapping : IEntityTypeConfiguration<AgregadoIrrigacao>
{
    public const string TableName = "Irrigacoes";
    public const string Schema = "dbo";
    public const string IndiceUnicoIdentificacao = "IX_Irrigacoes_ContaId_ChaveComparacao";
    public const int EstadoCadastralMaxLength = 20;

    public void Configure(EntityTypeBuilder<AgregadoIrrigacao> builder)
    {
        builder.ToTable(TableName, Schema);
        builder.HasKey(irrigacao => irrigacao.Id);
        builder.Property(irrigacao => irrigacao.IdPublico).IsRequired();
        builder.HasIndex(irrigacao => irrigacao.IdPublico).IsUnique();
        builder
            .Property(irrigacao => irrigacao.Identificacao)
            .HasColumnName(nameof(AgregadoIrrigacao.Identificacao))
            .HasMaxLength(Identificacao.TamanhoMaximoArmazenado)
            .HasConversion(
                identificacao => identificacao.Valor,
                valor => Identificacao.Criar(valor)
            )
            .IsRequired();
        builder
            .Property(irrigacao => irrigacao.ChaveComparacao)
            .HasMaxLength(Identificacao.TamanhoMaximoArmazenado)
            .IsRequired();
        builder
            .Property(irrigacao => irrigacao.EstadoCadastral)
            .HasConversion<string>()
            .HasMaxLength(EstadoCadastralMaxLength)
            .IsRequired();
        builder.Property(irrigacao => irrigacao.UltimaMovimentacao).IsRequired();
        builder
            .HasIndex(irrigacao => new { irrigacao.ContaId, irrigacao.ChaveComparacao })
            .IsUnique()
            .HasDatabaseName(IndiceUnicoIdentificacao);
    }
}
