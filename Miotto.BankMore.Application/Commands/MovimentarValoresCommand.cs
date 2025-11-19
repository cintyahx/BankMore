using MediatR;

namespace Miotto.BankMore.Application.Commands
{
    public record MovimentarValoresCommand(int? NumeroContaDestino, decimal Valor, char Tipo, Guid ChaveIdempotencia) : IRequest;
}
