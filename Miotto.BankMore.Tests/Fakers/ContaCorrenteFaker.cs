using Bogus;
using Miotto.BankMore.Domain.Entities;

namespace Miotto.BankMore.Tests.Fakers
{
    public static class ContaCorrenteFaker
    {
        public static ContaCorrente ContaValida()
        {
            return new Faker<ContaCorrente>()
                .Rules(static (fk, o) =>
                    {
                        o.Id = fk.Random.Guid();
                        o.Numero = fk.Random.Int(0, 999);
                        o.Saldo = fk.Random.Decimal(0, 999);
                        o.UserId = fk.Random.Guid();
                    }
                );
        }

        public static ContaCorrente ContaInvalida()
        {
            return new Faker<ContaCorrente>()
                .Rules(static (fk, o) =>
                {
                    o.Id = fk.Random.Guid();
                    o.Numero = fk.Random.Int(0, 999);
                    o.Saldo = fk.Random.Decimal(0, 999);
                    o.UserId = fk.Random.Guid();
                    o.IsActive = false;
                }
                );
        }
    }
}
