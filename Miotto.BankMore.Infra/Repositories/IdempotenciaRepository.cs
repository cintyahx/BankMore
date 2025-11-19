using Miotto.BankMore.Domain.Entities;
using Miotto.BankMore.Domain.Interfaces.Repositories;

namespace Miotto.BankMore.Infra.Repositories
{
    public class IdempotenciaRepository : RepositoryBase<Idempotencia>, IIdempotenciaRepository
    {
        public IdempotenciaRepository(BankMoreContext dbContext) : base(dbContext)
        {
        }
    }
}
