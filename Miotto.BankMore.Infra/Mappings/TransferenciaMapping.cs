using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Miotto.BankMore.Domain.Entities;

namespace Miotto.BankMore.Infra.Mappings
{
    public class TransferenciaMapping : IEntityTypeConfiguration<Transferencia>
    {
        public void Configure(EntityTypeBuilder<Transferencia> builder)
        {
            builder.Property(x => x.Id).IsRequired();
            builder.Property(x => x.Data).IsRequired();
            builder.Property(x => x.Valor).HasColumnType("DECIMAL(10, 2)");

            builder.Property(x => x.ContaOrigemId).IsRequired();
            //builder.HasOne(x => x.ContaOrigem)
            //    .WithMany(x => x.Transferencias)
            //    .HasForeignKey(x => x.ContaOrigemId);

            builder.Property(x => x.ContaDestinoId).IsRequired();
            //builder.HasOne(x => x.ContaDestino)
            //    .WithMany(x => x.Transferencias)
            //    .HasForeignKey(x => x.ContaDestinoId);
        }
    }
}