using MediatR;

namespace Miotto.BankMore.Application.Commands
{
    public record InativarContaCommand(Guid ContaId, string Password) : IRequest;
}
