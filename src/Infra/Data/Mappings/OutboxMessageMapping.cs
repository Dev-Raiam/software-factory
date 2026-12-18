using Irrigacao.Api.Infra.Outbox;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Irrigacao.Api.Infra.Data.Mappings;

public sealed class OutboxMessageMapping : IEntityTypeConfiguration<OutboxMessage>
{
    public const string TableName = "OutboxMessages";
    public const string Schema = "dbo";

    public void Configure(EntityTypeBuilder<OutboxMessage> builder)
    {
        builder.ToTable(TableName, Schema);
        builder.HasKey(message => message.Id);
        builder.Property(message => message.Id).ValueGeneratedNever();
        builder
            .Property(message => message.Type)
            .HasMaxLength(OutboxMessage.TypeMaxLength)
            .IsRequired();
        builder.Property(message => message.Payload).IsRequired();
        builder.Property(message => message.OccurredAt).IsRequired();
        builder.Property(message => message.Attempts).IsRequired();
        builder
            .Property(message => message.LastError)
            .HasMaxLength(OutboxMessage.LastErrorMaxLength);
        builder.HasIndex(message => new
        {
            message.PublishedAt,
            message.NextAttemptAt,
            message.OccurredAt,
        });
    }
}
