using MediatR;

namespace Miotto.BankMore.Application.Queries
{
    public record ObterSaldoQuery() : IRequest<ObterSaldoResponse>;
}
