using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace QuartoAgenteArmazenamento.Armazenamento;

public sealed class MensagemDeChatConfig : IEntityTypeConfiguration<MensagemDeChat>
{
    public void Configure(EntityTypeBuilder<MensagemDeChat> builder)
    {
        builder.ToTable("chat_message");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.MessageId)
            .IsRequired();

        builder.Property(x => x.Role)
            .IsRequired();

        builder.Property(x => x.SessionKey)
            .IsRequired();

        builder.Property(x => x.PayloadJson)
            .HasColumnName("payload")
            .HasColumnType("jsonb")
            .IsRequired();

        builder.HasIndex(x => new { x.SessionKey, x.Id });
    }
}