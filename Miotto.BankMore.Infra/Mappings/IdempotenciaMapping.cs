using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Miotto.BankMore.Domain.Entities;

namespace Miotto.BankMore.Infra.Mappings
{
    public class IdempotenciaMapping : IEntityTypeConfiguration<Idempotencia>
    {
        public void Configure(EntityTypeBuilder<Idempotencia> builder)
        {
            builder.Property(x => x.Id).IsRequired();
            builder.Property(x => x.ChaveIdempotencia).IsRequired();
            builder.Property(x => x.Request).HasMaxLength(1000);
            builder.Property(x => x.Response).HasMaxLength(1000);
        }
    }
}
