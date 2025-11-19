using MediatR;
using Microsoft.AspNetCore.Http;
using Miotto.BankMore.Application.Resources;
using Miotto.BankMore.Domain;
using Miotto.BankMore.Domain.Interfaces.Repositories;

namespace Miotto.BankMore.Application.Commands.Handlers
{
    public class InativarContaHandler : IRequestHandler<InativarContaCommand>
    {
        private readonly IContaRepository _contaRepository;
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public InativarContaHandler(IContaRepository contaRepository,
            IUsuarioRepository usuarioRepository,
            IHttpContextAccessor httpContextAccessor)
        {
            _contaRepository = contaRepository;
            _usuarioRepository = usuarioRepository;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task Handle(InativarContaCommand request, CancellationToken cancellationToken)
        {
            var userId = Guid.Parse(_httpContextAccessor.HttpContext.User.FindFirst("userId").Value);

            var user = await _usuarioRepository.GetAsync(userId);

            bool valid = PasswordHasher.VerifyPassword(request.Password, user.PasswordHash, user.Salt);

            if (!valid)
                throw new UnauthorizedAccessException(string.Format(ValidationResource.NotMatch, FieldResource.Password));

            await _contaRepository.InactivateAsync(request.ContaId);
        }
    }
}
