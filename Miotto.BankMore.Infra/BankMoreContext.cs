using Microsoft.EntityFrameworkCore;
using Miotto.BankMore.Infra.Mappings;

namespace Miotto.BankMore.Infra
{
    public class BankMoreContext : DbContext
    {
        protected BankMoreContext() { }

        public BankMoreContext(DbContextOptions<BankMoreContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new UsuarioMapping());
            modelBuilder.ApplyConfiguration(new ContaCorrenteMapping());
            modelBuilder.ApplyConfiguration(new IdempotenciaMapping());
            modelBuilder.ApplyConfiguration(new MovimentoMapping());
            modelBuilder.ApplyConfiguration(new TransferenciaMapping());

            base.OnModelCreating(modelBuilder);
        }
    }
}
