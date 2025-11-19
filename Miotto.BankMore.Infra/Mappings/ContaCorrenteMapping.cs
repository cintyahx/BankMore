using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Miotto.BankMore.Domain.Entities;

namespace Miotto.BankMore.Infra.Mappings
{
    public class ContaCorrenteMapping : IEntityTypeConfiguration<ContaCorrente>
    {
        public void Configure(EntityTypeBuilder<ContaCorrente> builder)
        {
            builder.Property(x => x.Id).IsRequired();
            builder.Property(x => x.Numero).IsRequired().HasMaxLength(10).ValueGeneratedOnAdd();
            builder.Property(x => x.Saldo).HasColumnType("DECIMAL(10, 2)");
        }
    }
}
