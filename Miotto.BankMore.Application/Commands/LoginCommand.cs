using MediatR;

namespace Miotto.BankMore.Application.Commands
{
    public record LoginCommand(string Identification, string Password) : IRequest<string>;
}
