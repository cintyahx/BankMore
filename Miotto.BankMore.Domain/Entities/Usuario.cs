using Miotto.BankMore.Domain.ValueObjects;

namespace Miotto.BankMore.Domain.Entities
{
    public class Usuario : BaseEntity
    {
        public string Nome { get; private set; }
        public Cpf Cpf { get; private set; }
        public string PasswordHash { get; private set; }
        public string Salt { get; private set; }

        public virtual ContaCorrente Conta { get; set; }

        public Usuario() { }

        public Usuario(string nome, string cpf, string passwordHash)
        {
            var (pass, salt) = PasswordHasher.CreatePasswordHash(passwordHash);
            var cpfObj = new Cpf(cpf);

            Nome = nome;
            Cpf = cpfObj;
            PasswordHash = passwordHash;
            Salt = salt;
        }
    }
}
