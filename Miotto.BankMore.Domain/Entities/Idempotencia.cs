namespace Miotto.BankMore.Domain.Entities
{
    public class Idempotencia : BaseEntity
    {
        public Guid ChaveIdempotencia { get; set; }
        public string Request { get; set; }
        public string Response { get; set; }
    }
}
