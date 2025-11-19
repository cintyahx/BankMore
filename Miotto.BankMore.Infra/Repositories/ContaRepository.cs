using Microsoft.EntityFrameworkCore;
using Miotto.BankMore.Domain.Entities;
using Miotto.BankMore.Domain.Interfaces.Repositories;

namespace Miotto.BankMore.Infra.Repositories
{
    public class ContaRepository : RepositoryBase<ContaCorrente>, IContaRepository
    {
        public ContaRepository(BankMoreContext dbContext) : base(dbContext)
        {
        }

        public Task<ContaCorrente?> GetByNumeroAsync(int numero)
        {
            return Set.Where(x => x.Numero == numero).FirstOrDefaultAsync();
        }

        public Task<ContaCorrente?> GetByUserIdAsync(Guid userId)
        {
            return Set.Where(x => x.UserId == userId).FirstOrDefaultAsync();
        }

        public async Task AtualizarSaldoAsync(ContaCorrente conta, decimal valor, char tipoMovimento)
        {
            if (tipoMovimento == 'D')
            {
                conta.Saldo -= valor;
            }
            else
            {
                conta.Saldo += valor;
            }

            await UpdateAsync(conta);
        }
    }
}
