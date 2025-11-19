using MediatR;
using Microsoft.AspNetCore.Mvc;
using Miotto.BankMore.Application.Commands;

namespace Miotto.BankMore.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Efetua Login.
        /// </summary>
        /// <returns>Token de autorizacao</returns>
        /// <response code="200">Retorna Token de autorizacao</response>
        /// <response code="400">Usuario ou senha incorretos</response>
        [HttpPost("login")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login([FromBody] LoginCommand command)
        {
            var token = await _mediator.Send(command);

            return string.IsNullOrWhiteSpace(token)
                        ? Unauthorized(new
                        {
                            message = "Usuário ou senha incorretos",
                            type = "USER_UNAUTHORIZED"
                        })
                        : Ok(new { token });
        }
    }
}
