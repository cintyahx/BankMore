using MediatR;
using Microsoft.AspNetCore.Http;
using Miotto.BankMore.Application.Commands;
using Miotto.BankMore.Application.Commands.Handlers;
using Miotto.BankMore.Domain.Entities;
using Miotto.BankMore.Domain.Interfaces.Repositories;
using Miotto.BankMore.Tests.Fakers;
using Moq;
using System.Security.Claims;

namespace Miotto.BankMore.Tests.Unit.Application.Commands
{
    public class TransferirValoresHandlerTests
    {
        private static IHttpContextAccessor CreateHttpAccessorWithContaId(Guid contaId)
        {
            var httpContext = new DefaultHttpContext();
            httpContext.User = new ClaimsPrincipal(new ClaimsIdentity(new[]
            {
                new Claim("contaId", contaId.ToString())
            }));

            var mockAccessor = new Mock<IHttpContextAccessor>();
            mockAccessor.Setup(a => a.HttpContext).Returns(httpContext);
            return mockAccessor.Object;
        }

        [Fact]
        public async Task Handle_When_IdempotenciaExists_Returns_WithoutProcessing()
        {
            // Arrange
            var chave = Guid.NewGuid();
            var mockIdem = new Mock<IIdempotenciaRepository>();
            mockIdem.Setup(r => r.GetAsync(chave)).ReturnsAsync(new Idempotencia { ChaveIdempotencia = chave });

            var mockContaRepo = new Mock<IContaRepository>();
            var mockTransferenciaRepo = new Mock<ITransferenciaRepository>();
            var mockMediator = new Mock<IMediator>();

            var handler = new TransferirValoresHandler(
                CreateHttpAccessorWithContaId(Guid.NewGuid()),
                mockContaRepo.Object,
                mockMediator.Object,
                mockTransferenciaRepo.Object,
                mockIdem.Object);

            var command = new TransferirValoresCommand(123, 10m, chave);

            // Act
            await handler.Handle(command, CancellationToken.None);

            // Assert - nothing else should be called
            mockMediator.Verify(m => m.Send(It.IsAny<IRequest>(), It.IsAny<CancellationToken>()), Times.Never);
            mockTransferenciaRepo.Verify(t => t.CreateAsync(It.IsAny<Transferencia>()), Times.Never);
            mockIdem.Verify(i => i.CreateAsync(It.IsAny<Idempotencia>()), Times.Never);
        }

        [Fact]
        public async Task Handle_When_ContaDestinoIsNull_Throws_INVALID_ACCOUNT()
        {
            // Arrange
            var chave = Guid.NewGuid();
            var mockIdem = new Mock<IIdempotenciaRepository>();
            mockIdem.Setup(r => r.GetAsync(chave)).ReturnsAsync((Idempotencia?)null);

            var mockContaRepo = new Mock<IContaRepository>();
            mockContaRepo.Setup(c => c.GetByNumeroAsync(It.IsAny<int>())).ReturnsAsync((ContaCorrente?)null);

            var mockTransferenciaRepo = new Mock<ITransferenciaRepository>();
            var mockMediator = new Mock<IMediator>();

            var handler = new TransferirValoresHandler(
                CreateHttpAccessorWithContaId(Guid.NewGuid()),
                mockContaRepo.Object,
                mockMediator.Object,
                mockTransferenciaRepo.Object,
                mockIdem.Object);

            var command = new TransferirValoresCommand(999, 1m, chave);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => handler.Handle(command, CancellationToken.None));
            Assert.Equal("INVALID_ACCOUNT", ex.Message);

            mockMediator.Verify(m => m.Send(It.IsAny<IRequest>(), It.IsAny<CancellationToken>()), Times.Never);
            mockTransferenciaRepo.Verify(t => t.CreateAsync(It.IsAny<Transferencia>()), Times.Never);
        }

        [Fact]
        public async Task Handle_When_ContaDestinoInactive_Throws_INVALID_ACCOUNT()
        {
            // Arrange
            var chave = Guid.NewGuid();
            var contaDestino = ContaCorrenteFaker.ContaInvalida();

            var mockIdem = new Mock<IIdempotenciaRepository>();
            mockIdem.Setup(r => r.GetAsync(chave)).ReturnsAsync((Idempotencia?)null);

            var mockContaRepo = new Mock<IContaRepository>();
            mockContaRepo.Setup(c => c.GetByNumeroAsync(It.IsAny<int>())).ReturnsAsync(contaDestino);

            var mockTransferenciaRepo = new Mock<ITransferenciaRepository>();
            var mockMediator = new Mock<IMediator>();

            var handler = new TransferirValoresHandler(
                CreateHttpAccessorWithContaId(Guid.NewGuid()),
                mockContaRepo.Object,
                mockMediator.Object,
                mockTransferenciaRepo.Object,
                mockIdem.Object);

            var command = new TransferirValoresCommand(contaDestino.Numero, 1m, chave);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => handler.Handle(command, CancellationToken.None));
            Assert.Equal("INVALID_ACCOUNT", ex.Message);

            mockMediator.Verify(m => m.Send(It.IsAny<IRequest>(), It.IsAny<CancellationToken>()), Times.Never);
            mockTransferenciaRepo.Verify(t => t.CreateAsync(It.IsAny<Transferencia>()), Times.Never);
        }

        [Fact]
        public async Task Handle_HappyPath_SendsDebitAndCredit_AndCreatesTransferAndIdempotencia()
        {
            // Arrange
            var chave = Guid.NewGuid();
            var contaOrigemId = Guid.NewGuid();
            var valor = 250.75m;

            var contaDestino = ContaCorrenteFaker.ContaValida();

            var mockIdem = new Mock<IIdempotenciaRepository>();
            mockIdem.Setup(r => r.GetAsync(chave)).ReturnsAsync((Idempotencia?)null);
            mockIdem.Setup(i => i.CreateAsync(It.IsAny<Idempotencia>())).ReturnsAsync((Idempotencia i) => i);

            var mockContaRepo = new Mock<IContaRepository>();
            mockContaRepo.Setup(c => c.GetByNumeroAsync(contaDestino.Numero)).ReturnsAsync(contaDestino);

            var mockTransferenciaRepo = new Mock<ITransferenciaRepository>();
            Transferencia? capturedTransfer = null;
            mockTransferenciaRepo.Setup(t => t.CreateAsync(It.IsAny<Transferencia>()))
                                 .Callback<Transferencia>(tr => capturedTransfer = tr)
                                 .ReturnsAsync((Transferencia tr) => tr);

            var mockMediator = new Mock<IMediator>();

            var handler = new TransferirValoresHandler(
                CreateHttpAccessorWithContaId(contaOrigemId),
                mockContaRepo.Object,
                mockMediator.Object,
                mockTransferenciaRepo.Object,
                mockIdem.Object);

            var command = new TransferirValoresCommand(contaDestino.Numero, valor, chave);

            // Act
            await handler.Handle(command, CancellationToken.None);

            // Assert
            // mediator should be invoked twice: debit and credit
            mockMediator.Verify(m => m.Send(It.IsAny<MovimentarValoresCommand>(), It.IsAny<CancellationToken>()), Times.Exactly(2));

            // Transferencia created with expected values
            mockTransferenciaRepo.Verify(t => t.CreateAsync(It.IsAny<Transferencia>()), Times.Once);
            Assert.NotNull(capturedTransfer);
            Assert.Equal(contaOrigemId, capturedTransfer!.ContaOrigemId);
            Assert.Equal(contaDestino.Id, capturedTransfer.ContaDestinoId);
            Assert.Equal(valor, capturedTransfer.Valor);

            // Idempotencia recorded
            mockIdem.Verify(i => i.CreateAsync(It.Is<Idempotencia>(id => id.ChaveIdempotencia == chave && !string.IsNullOrWhiteSpace(id.Request))), Times.Once);
        }
    }
}
