using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Miotto.BankMore.Application.Commands;
using Miotto.BankMore.Application.Queries;

namespace Miotto.BankMore.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ContaController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ContaController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Cria uma nova Conta Corrente.
        /// </summary>
        /// <returns>Id da Conta</returns>
        /// <response code="200">Retorna Id da Conta</response>
        /// <response code="400">Dados incorretos</response>
        [AllowAnonymous]
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] CreateContaCommand command)
        {
            var contaId = await _mediator.Send(command);

            return Created(nameof(Create), new { contaId });
        }

        /// <summary>
        /// Inativa uma Conta Corrente.
        /// </summary>
        /// <response code="204">Sucesso</response>
        /// <response code="400">Dados incorretos</response>
        /// <response code="403">Token invalido</response>
        [HttpPost("inativar")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Inativar([FromBody] InativarContaCommand command)
        {
            await _mediator.Send(command);

            return NoContent();
        }

        /// <summary>
        /// Obtem o saldo da Conta Corrente
        /// </summary>
        /// <returns>Dados da conta e saldo atual</returns>
        /// <response code="200">Sucesso</response>
        /// <response code="400">Dados incorretos</response>
        /// <response code="403">Token invalido</response>
        [HttpGet("saldo")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> ObterSaldo()
        {
            var command = new ObterSaldoQuery();

            var saldo = await _mediator.Send(command);

            return Ok(saldo);
        }

        /// <summary>
        /// Registra a movimentacao financeira na Conta Corrente
        /// </summary>
        /// <response code="200">Conta inativada com sucesso</response>
        /// <response code="400">Dados incorretos</response>
        /// <response code="403">Token invalido</response>
        [HttpPost("movimentar")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> MovimentarValores([FromBody] MovimentarValoresCommand command)
        {
            await _mediator.Send(command);

            return NoContent();
        }
    }
}
