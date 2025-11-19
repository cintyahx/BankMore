using MediatR;
using Microsoft.AspNetCore.Http;
using Miotto.BankMore.Domain.Interfaces.Repositories;

namespace Miotto.BankMore.Application.Queries.Handlers
{
    public class ObterSaldoHandler : IRequestHandler<ObterSaldoQuery, ObterSaldoResponse>
    {
        private readonly IContaRepository _contaRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUsuarioRepository _usuarioRepository;

        public ObterSaldoHandler(IContaRepository contaRepository, 
            IHttpContextAccessor httpContextAccessor, 
            IUsuarioRepository usuarioRepository)
        {
            _contaRepository = contaRepository;
            _httpContextAccessor = httpContextAccessor;
            _usuarioRepository = usuarioRepository;
        }

        public async Task<ObterSaldoResponse> Handle(ObterSaldoQuery request, CancellationToken cancellationToken)
        {
            var userId = _httpContextAccessor.HttpContext.User.FindFirst("userId").Value;
            var contaId = _httpContextAccessor.HttpContext.User.FindFirst("contaId").Value;

            var user = await _usuarioRepository.GetAsync(Guid.Parse(userId));
            var conta = await _contaRepository.GetAsync(Guid.Parse(contaId));

            var result = new ObterSaldoResponse()
            {
                NumeroConta = conta.Numero,
                NomeTitular = user.Nome,
                DataConsulta = DateTime.Now,
                SaldoAtual = conta.Saldo
            };

            return result;
        }
    }
}
