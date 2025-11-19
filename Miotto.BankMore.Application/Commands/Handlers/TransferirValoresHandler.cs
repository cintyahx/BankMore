using MediatR;
using Microsoft.AspNetCore.Http;
using Miotto.BankMore.Domain.Entities;
using Miotto.BankMore.Domain.Interfaces.Repositories;
using System.Text.Json;

namespace Miotto.BankMore.Application.Commands.Handlers
{
    public class TransferirValoresHandler : IRequestHandler<TransferirValoresCommand>
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IContaRepository _contaRepository;
        private readonly ITransferenciaRepository _transferenciaRepository;
        private readonly IMediator _mediator;
        private readonly IIdempotenciaRepository _idempotenciaRepository;

        public TransferirValoresHandler(IHttpContextAccessor httpContextAccessor,
            IContaRepository contaRepository,
            IMediator mediator,
            ITransferenciaRepository transferenciaRepository,
            IIdempotenciaRepository idempotenciaRepository)
        {
            _httpContextAccessor = httpContextAccessor;
            _contaRepository = contaRepository;
            _mediator = mediator;
            _transferenciaRepository = transferenciaRepository;
            _idempotenciaRepository = idempotenciaRepository;
        }

        public async Task Handle(TransferirValoresCommand request, CancellationToken cancellationToken)
        {
            var idempotenciaDb = await _idempotenciaRepository.GetAsync(request.ChaveIdempotencia);

            if (idempotenciaDb is not null)
            {
                return;
            }

            var contaIdToken = _httpContextAccessor.HttpContext?.User?.FindFirst("contaId")?.Value;

            var contaDestino = await _contaRepository.GetByNumeroAsync(request.NumeroContaDestino);

            if (contaDestino is null || !contaDestino.IsActive)
                throw new InvalidOperationException("INVALID_ACCOUNT");

            var commandDebito = new MovimentarValoresCommand(null, request.Valor, 'D', request.ChaveIdempotencia);
            var commandCredito = new MovimentarValoresCommand(request.NumeroContaDestino, request.Valor, 'C', request.ChaveIdempotencia);

            await _mediator.Send(commandDebito, cancellationToken);
            await _mediator.Send(commandCredito, cancellationToken);

            var transferencia = new Transferencia()
            {
                ContaOrigemId = Guid.Parse(contaIdToken),
                ContaDestinoId = contaDestino.Id,
                Valor = request.Valor
            };

            var idempotencia = new Idempotencia()
            {
                ChaveIdempotencia = request.ChaveIdempotencia,
                Request = JsonSerializer.Serialize(request),
                Response = ""
            };

            await _transferenciaRepository.CreateAsync(transferencia);

            await _idempotenciaRepository.CreateAsync(idempotencia);
        }
    }
}
