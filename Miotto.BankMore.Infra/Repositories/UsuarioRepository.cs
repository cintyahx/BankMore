using Microsoft.EntityFrameworkCore;
using Miotto.BankMore.Domain.Entities;
using Miotto.BankMore.Domain.Interfaces.Repositories;

namespace Miotto.BankMore.Infra.Repositories
{
    public class UsuarioRepository : RepositoryBase<Usuario>, IUsuarioRepository
    {
        public UsuarioRepository(BankMoreContext dbContext) : base(dbContext)
        {
        }

        public async Task<Usuario?> GetByCpfAsync(string cpf)
        {
            return await Set.Where(x => x.Cpf.Numero == cpf).FirstOrDefaultAsync();
        }
    }
}
