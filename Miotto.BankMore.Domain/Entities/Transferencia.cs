namespace Miotto.BankMore.Domain.Entities
{
    public class Transferencia : BaseEntity
    {
        public Guid ContaOrigemId { get; set; }
        public Guid ContaDestinoId { get; set; }
        public DateOnly Data { get; set; } = DateOnly.FromDateTime(DateTime.Now);
        public decimal Valor { get; set; }
    }
}
