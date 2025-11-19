using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Miotto.BankMore.Application.Commands;

namespace Miotto.BankMore.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class TransferenciaController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TransferenciaController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Realiza transferencia entre contas da mesma instituico
        /// </summary>
        /// <response code="204">Sucesso</response>
        /// <response code="400">Dados incorretos</response>
        /// <response code="403">Token invalido</response>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Transferir([FromBody] TransferirValoresCommand command)
        {
            await _mediator.Send(command);

            return NoContent();
        }
    }
}
