namespace Miotto.BankMore.Domain.Entities
{
    public class Movimento : BaseEntity
    {
        public DateOnly Data { get; set; } = DateOnly.FromDateTime(DateTime.Now);
        public char Tipo { get; set; }
        public decimal Valor { get; set; }

        public Guid ContaId { get; set; }
        public virtual ContaCorrente Conta { get; set; }
    }
}
