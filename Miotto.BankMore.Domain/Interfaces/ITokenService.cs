namespace Miotto.BankMore.Domain.Interfaces
{
    public interface ITokenService
    {
        string GenerateToken(Guid userId, Guid contaId);
    }
}
