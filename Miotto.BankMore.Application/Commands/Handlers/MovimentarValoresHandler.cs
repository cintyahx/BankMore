using MediatR;
using Microsoft.AspNetCore.Http;
using Miotto.BankMore.Domain.Entities;
using Miotto.BankMore.Domain.Interfaces.Repositories;
using System.Text.Json;

namespace Miotto.BankMore.Application.Commands.Handlers
{
    public class MovimentarValoresHandler : IRequestHandler<MovimentarValoresCommand>
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IContaRepository _contaRepository;
        private readonly IMovimentoRepository _movimentoRepository;
        private readonly IIdempotenciaRepository _idempotenciaRepository;

        public MovimentarValoresHandler(IHttpContextAccessor httpContextAccessor,
            IContaRepository contaRepository,
            IMovimentoRepository movimentoRepository,
            IIdempotenciaRepository idempotenciaRepository)
        {
            _httpContextAccessor = httpContextAccessor;
            _contaRepository = contaRepository;
            _movimentoRepository = movimentoRepository;
            _idempotenciaRepository = idempotenciaRepository;
        }

        public async Task Handle(MovimentarValoresCommand request, CancellationToken cancellationToken)
        {
            var idempotenciaDb = await _idempotenciaRepository.GetAsync(request.ChaveIdempotencia);

            if (idempotenciaDb is not null)
            {
                return;
            }

            var contaIdToken = _httpContextAccessor.HttpContext?.User?.FindFirst("contaId")?.Value;

            var contaIdLogin = Guid.Parse(contaIdToken);

            var conta = request.NumeroContaDestino.HasValue
                ? await _contaRepository.GetByNumeroAsync(request.NumeroContaDestino.Value)
                : await _contaRepository.GetAsync(contaIdLogin);

            if (conta is null)
                throw new InvalidOperationException("INVALID_ACCOUNT");

            if (!conta.IsActive)
                throw new InvalidOperationException("INACTIVE_ACCOUNT");

            if (!conta.Id.Equals(contaIdLogin) && request.Tipo == 'C')
                throw new InvalidOperationException("INVALID_TYPE");

            var movimento = new Movimento()
            {
                Tipo = request.Tipo,
                Valor = request.Valor,
                ContaId = conta.Id

            };

            var idempotencia = new Idempotencia()
            {
                ChaveIdempotencia = request.ChaveIdempotencia,
                Request = JsonSerializer.Serialize(request),
                Response = ""
            };

            await _movimentoRepository.CreateAsync(movimento);
            await _contaRepository.AtualizarSaldoAsync(conta, request.Valor, request.Tipo);

            await _idempotenciaRepository.CreateAsync(idempotencia);
        }
    }
}
