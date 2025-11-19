using Miotto.BankMore.Domain.Entities;
using Miotto.BankMore.Domain.Interfaces.Repositories;

namespace Miotto.BankMore.Infra.Repositories
{
    public class MovimentoRepository : RepositoryBase<Movimento>, IMovimentoRepository
    {
        public MovimentoRepository(BankMoreContext dbContext) : base(dbContext)
        {
        }
    }
}
