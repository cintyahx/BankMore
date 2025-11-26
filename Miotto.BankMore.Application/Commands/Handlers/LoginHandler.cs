using MediatR;
using Miotto.BankMore.Application.Resources;
using Miotto.BankMore.Domain;
using Miotto.BankMore.Domain.Entities;
using Miotto.BankMore.Domain.Interfaces;
using Miotto.BankMore.Domain.Interfaces.Repositories;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Miotto.BankMore.Application.Commands.Handlers
{
    public class LoginHandler : IRequestHandler<LoginCommand, string>
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IContaRepository _contaRepository;
        private readonly ITokenService _tokenService;

        public LoginHandler(IUsuarioRepository usuarioRepository, IContaRepository contaRepository, ITokenService tokenService)
        {
            _usuarioRepository = usuarioRepository;
            _contaRepository = contaRepository;
            _tokenService = tokenService;
        }

        public async Task<string> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var (user, conta) = await TryGetByCpf(request.Identification);

            if (user is null)
            {
                (user, conta) = await TryGetByNumeroConta(request.Identification);
            }

            if (user is null || conta is null)
                throw new UnauthorizedAccessException(string.Format(ValidationResource.Incorrect, FieldResource.Identification));

            if (!user.IsActive)
                throw new UnauthorizedAccessException(string.Format(ValidationResource.Inactive, FieldResource.User));

            bool valid = PasswordHasher.VerifyPassword(request.Password, user.PasswordHash, user.Salt);

            if (!valid)
                throw new UnauthorizedAccessException(string.Format(ValidationResource.NotMatch, FieldResource.Password));

            return _tokenService.GenerateToken(user.Id, conta.Id);
        }

        private async Task<(Usuario?, ContaCorrente?)> TryGetByCpf(string identification)
        {
            var user = await _usuarioRepository.GetByCpfAsync(identification);

            if (user is null)
                return (null, null);

            var conta = await _contaRepository.GetByUserIdAsync(user.Id);

            return (user, conta);
        }

        private async Task<(Usuario?, ContaCorrente?)> TryGetByNumeroConta(string identification)
        {
            var isValid = int.TryParse(identification, out var numero);
            if(!isValid)
                return (null, null);

            var conta = await _contaRepository.GetByNumeroAsync(numero);

            if (conta is null)
                return (null, null);

            var user = await _usuarioRepository.GetAsync(conta.Id);

            return (user, conta);
        }
    }
}
