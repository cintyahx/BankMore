using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Miotto.BankMore.Domain.Entities;
using Miotto.BankMore.Domain.ValueObjects;

namespace Miotto.BankMore.Infra.Mappings
{
    public class UsuarioMapping : IEntityTypeConfiguration<Usuario>
    {
        public void Configure(EntityTypeBuilder<Usuario> builder)
        {
            builder.Property(x => x.Id).IsRequired();
            builder.Property(x => x.Nome).IsRequired().HasMaxLength(100);
            //builder.Property(x => x.Cpf).IsRequired().HasMaxLength(11)
            //    .HasConversion(cpf => cpf.Numero,
            //                   value => new Cpf(value));

            builder.OwnsOne(x => x.Cpf)
                .Property(x => x.Numero)
                .IsRequired()
                .HasMaxLength(11)
                .HasColumnName("Cpf");
            builder.Property(x => x.PasswordHash).IsRequired().HasMaxLength(100);
            builder.Property(x => x.Salt).IsRequired().HasMaxLength(100);

            //builder.HasOne(x => x.Conta)
            //    .WithOne(x => x.User)
            //    .HasForeignKey<ContaCorrente>(x => x.UserId);
        }
    }
}