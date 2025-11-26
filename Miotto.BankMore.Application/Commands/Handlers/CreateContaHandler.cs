using MediatR;
using Miotto.BankMore.Domain.Entities;
using Miotto.BankMore.Domain.Interfaces.Repositories;
using System.Text.Json;

namespace Miotto.BankMore.Application.Commands.Handlers
{
    public class CreateContaHandler : IRequestHandler<CreateContaCommand, Guid>
    {
        private readonly IContaRepository _contaRepository;
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IIdempotenciaRepository _idempotenciaRepository;

        public CreateContaHandler(IContaRepository contaRepository,
            IUsuarioRepository usuarioRepository,
            IIdempotenciaRepository idempotenciaRepository)
        {
            _contaRepository = contaRepository;
            _usuarioRepository = usuarioRepository;
            _idempotenciaRepository = idempotenciaRepository;
        }

        public async Task<Guid> Handle(CreateContaCommand request, CancellationToken cancellationToken)
        {
            var idempotenciaDb = await _idempotenciaRepository.GetAsync(request.ChaveIdempotencia);

            if (idempotenciaDb is not null)
            {
                return JsonSerializer.Deserialize<Guid>(idempotenciaDb.Response);
            }

            var user = await _usuarioRepository.GetByCpfAsync(request.Cpf);

            if (user is not null)
                throw new InvalidOperationException("USER_ALREADY_EXISTS");

            var usuario = new Usuario(request.Nome, request.Cpf, request.Password);

            var newUser = await _usuarioRepository.CreateAsync(usuario);

            var conta = new ContaCorrente()
            {
                UserId = newUser.Id
            };

            var idempotencia = new Idempotencia()
            {
                ChaveIdempotencia = request.ChaveIdempotencia,
                Request = JsonSerializer.Serialize(request),
                Response = JsonSerializer.Serialize(conta.Id)
            };

            var result = await _contaRepository.CreateAsync(conta);
            await _idempotenciaRepository.CreateAsync(idempotencia);

            return result.Id;
        }
    }
}