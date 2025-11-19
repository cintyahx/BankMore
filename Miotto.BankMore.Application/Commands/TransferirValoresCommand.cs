using MediatR;

namespace Miotto.BankMore.Application.Commands
{
    public record TransferirValoresCommand(int NumeroContaDestino, decimal Valor, Guid ChaveIdempotencia) : IRequest;
}
