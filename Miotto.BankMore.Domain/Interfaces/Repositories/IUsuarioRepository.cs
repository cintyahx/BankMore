using Miotto.BankMore.Domain.Entities;

namespace Miotto.BankMore.Domain.Interfaces.Repositories
{
    public interface IUsuarioRepository : IRepository<Usuario>
    {
        Task<Usuario?> GetByCpfAsync(string cpf);
    }
}
