namespace Miotto.BankMore.Domain.Entities
{
    public class ContaCorrente : BaseEntity
    {
        public int Numero { get; set; }
        public decimal Saldo { get; set; }

        public Guid UserId { get; set; }
        public virtual Usuario User { get; set; }

        public virtual IEnumerable<Movimento> Movimentos { get; set; }
    }
}
