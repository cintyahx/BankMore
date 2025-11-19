using MediatR;

namespace Miotto.BankMore.Application.Commands
{
    public record CreateContaCommand(string Nome, string Cpf, string Password, Guid ChaveIdempotencia) : IRequest<Guid>;
}
