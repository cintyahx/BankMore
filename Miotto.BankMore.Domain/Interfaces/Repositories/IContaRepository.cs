using Miotto.BankMore.Domain.Entities;

namespace Miotto.BankMore.Domain.Interfaces.Repositories
{
    public interface IContaRepository : IRepository<ContaCorrente>
    {
        Task<ContaCorrente?> GetByNumeroAsync(int numero);
        Task<ContaCorrente?> GetByUserIdAsync(Guid userId);
        Task AtualizarSaldoAsync(ContaCorrente conta, decimal valor, char tipoMovimento);
    }
}