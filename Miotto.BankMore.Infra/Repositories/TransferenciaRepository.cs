using Miotto.BankMore.Domain.Entities;
using Miotto.BankMore.Domain.Interfaces.Repositories;

namespace Miotto.BankMore.Infra.Repositories
{
    public class TransferenciaRepository : RepositoryBase<Transferencia>, ITransferenciaRepository
    {
        public TransferenciaRepository(BankMoreContext dbContext) : base(dbContext)
        {
        }
    }
}
