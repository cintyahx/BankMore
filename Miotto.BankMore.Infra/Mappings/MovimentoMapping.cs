using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Miotto.BankMore.Domain.Entities;

namespace Miotto.BankMore.Infra.Mappings
{
    public class MovimentoMapping : IEntityTypeConfiguration<Movimento>
    {
        public void Configure(EntityTypeBuilder<Movimento> builder)
        {
            builder.Property(x => x.Id).IsRequired();
            builder.Property(x => x.Data).HasDefaultValue(DateOnly.FromDateTime(DateTime.Now));
            builder.Property(x => x.Tipo).IsRequired().HasMaxLength(1);
            builder.Property(x => x.Valor).HasColumnType("DECIMAL(10, 2)");

            //builder.Property(x => x.ContaId).IsRequired();
            //builder.HasOne(x => x.Conta)
            //    .WithMany(x => x.Movimentos)
            //    .HasForeignKey(x => x.ContaId);
        }
    }
}
