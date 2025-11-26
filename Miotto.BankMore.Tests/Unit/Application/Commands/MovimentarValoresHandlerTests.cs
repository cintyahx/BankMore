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
    public class MovimentarValoresHandlerTests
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
        public async Task Handle_When_IdempotenciaExists_ReturnsWithoutProcessing()
        {
            // Arrange
            var chave = Guid.NewGuid();
            var mockIdem = new Mock<IIdempotenciaRepository>();
            mockIdem.Setup(r => r.GetAsync(chave)).ReturnsAsync(new Idempotencia { ChaveIdempotencia = chave });

            var mockConta = new Mock<IContaRepository>();
            var mockMov = new Mock<IMovimentoRepository>();

            var handler = new MovimentarValoresHandler(
                CreateHttpAccessorWithContaId(Guid.NewGuid()),
                mockConta.Object,
                mockMov.Object,
                mockIdem.Object);

            var command = new MovimentarValoresCommand(1, 10m, 'D', chave);

            // Act
            await handler.Handle(command, CancellationToken.None);

            // Assert - no repo methods called
            mockMov.Verify(m => m.CreateAsync(It.IsAny<Movimento>()), Times.Never);
            mockConta.Verify(c => c.AtualizarSaldoAsync(It.IsAny<ContaCorrente>(), It.IsAny<decimal>(), It.IsAny<char>()), Times.Never);
            mockIdem.Verify(i => i.CreateAsync(It.IsAny<Idempotencia>()), Times.Never);
        }

        [Fact]
        public async Task Handle_When_AccountNotFound_ThrowsInvalidOperationException_INVALID_ACCOUNT()
        {
            // Arrange
            var chave = Guid.NewGuid();
            var contaLogin = Guid.NewGuid();

            var mockIdem = new Mock<IIdempotenciaRepository>();
            mockIdem.Setup(r => r.GetAsync(chave)).ReturnsAsync((Idempotencia?)null);

            var mockConta = new Mock<IContaRepository>();
            // GetAsync returns null to simulate missing account
            mockConta.Setup(c => c.GetAsync(contaLogin)).ReturnsAsync((ContaCorrente?)null);

            var mockMov = new Mock<IMovimentoRepository>();

            var handler = new MovimentarValoresHandler(
                CreateHttpAccessorWithContaId(contaLogin),
                mockConta.Object,
                mockMov.Object,
                mockIdem.Object);

            var command = new MovimentarValoresCommand(null, 5m, 'D', chave);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => handler.Handle(command, CancellationToken.None));
            Assert.Equal("INVALID_ACCOUNT", ex.Message);

            mockMov.Verify(m => m.CreateAsync(It.IsAny<Movimento>()), Times.Never);
        }

        [Fact]
        public async Task Handle_When_AccountIsInactive_ThrowsInvalidOperationException_INACTIVE_ACCOUNT()
        {
            // Arrange
            var chave = Guid.NewGuid();

            var mockIdem = new Mock<IIdempotenciaRepository>();
            mockIdem.Setup(r => r.GetAsync(chave)).ReturnsAsync((Idempotencia?)null);

            var conta = ContaCorrenteFaker.ContaValida();
            conta.IsActive = false;

            var mockConta = new Mock<IContaRepository>();
            mockConta.Setup(c => c.GetAsync(conta.Id)).ReturnsAsync(conta);

            var mockMov = new Mock<IMovimentoRepository>();

            var handler = new MovimentarValoresHandler(
                CreateHttpAccessorWithContaId(conta.Id),
                mockConta.Object,
                mockMov.Object,
                mockIdem.Object);

            var command = new MovimentarValoresCommand(null, 5m, 'D', chave);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => handler.Handle(command, CancellationToken.None));
            Assert.Equal("INACTIVE_ACCOUNT", ex.Message);

            mockMov.Verify(m => m.CreateAsync(It.IsAny<Movimento>()), Times.Never);
        }

        [Fact]
        public async Task Handle_When_TipoC_And_ContaDoesNotMatchLogin_ThrowsInvalidOperationException_INVALID_TYPE()
        {
            // Arrange
            var chave = Guid.NewGuid();
            var contaLogin = ContaCorrenteFaker.ContaValida();
            var otherConta = ContaCorrenteFaker.ContaValida();

            var mockIdem = new Mock<IIdempotenciaRepository>();
            mockIdem.Setup(r => r.GetAsync(chave)).ReturnsAsync((Idempotencia?)null);

            var mockConta = new Mock<IContaRepository>();
            // Use GetAsync path (NumeroContaDestino == null)
            mockConta.Setup(c => c.GetAsync(contaLogin.Id)).ReturnsAsync(otherConta);

            var mockMov = new Mock<IMovimentoRepository>();

            var handler = new MovimentarValoresHandler(
                CreateHttpAccessorWithContaId(contaLogin.Id),
                mockConta.Object,
                mockMov.Object,
                mockIdem.Object);

            var command = new MovimentarValoresCommand(null, 20m, 'C', chave);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => handler.Handle(command, CancellationToken.None));
            Assert.Equal("INVALID_TYPE", ex.Message);

            mockMov.Verify(m => m.CreateAsync(It.IsAny<Movimento>()), Times.Never);
        }

        [Fact]
        public async Task Handle_HappyPath_CreatesMovimento_UpdatesSaldo_And_CreatesIdempotencia_When_NumeroContaDestino_NotProvided()
        {
            // Arrange
            var chave = Guid.NewGuid();

            var mockIdem = new Mock<IIdempotenciaRepository>();
            mockIdem.Setup(r => r.GetAsync(chave)).ReturnsAsync((Idempotencia?)null);

            var conta = ContaCorrenteFaker.ContaValida();

            var mockConta = new Mock<IContaRepository>();
            mockConta.Setup(c => c.GetAsync(conta.Id)).ReturnsAsync(conta);
            mockConta.Setup(c => c.AtualizarSaldoAsync(conta, It.IsAny<decimal>(), It.IsAny<char>())).Returns(Task.CompletedTask).Verifiable();

            Idempotencia? capturedIdemp = null;
            var mockIdemCreate = mockIdem.Setup(i => i.CreateAsync(It.IsAny<Idempotencia>()))
                                         .Callback<Idempotencia>(i => capturedIdemp = i)
                                         .ReturnsAsync((Idempotencia i) => i);

            Movimento? capturedMov = null;
            var mockMov = new Mock<IMovimentoRepository>();
            mockMov.Setup(m => m.CreateAsync(It.IsAny<Movimento>()))
                   .Callback<Movimento>(m => capturedMov = m)
                   .ReturnsAsync((Movimento m) => m);

            var handler = new MovimentarValoresHandler(
                CreateHttpAccessorWithContaId(conta.Id),
                mockConta.Object,
                mockMov.Object,
                mockIdem.Object);

            var command = new MovimentarValoresCommand(null, 15.5m, 'D', chave);

            // Act
            await handler.Handle(command, CancellationToken.None);

            // Assert
            mockMov.Verify(m => m.CreateAsync(It.IsAny<Movimento>()), Times.Once);
            mockConta.Verify(c => c.AtualizarSaldoAsync(conta, command.Valor, command.Tipo), Times.Once);
            mockIdem.Verify(i => i.CreateAsync(It.IsAny<Idempotencia>()), Times.Once);

            Assert.NotNull(capturedMov);
            Assert.Equal(command.Tipo, capturedMov.Tipo);
            Assert.Equal(command.Valor, capturedMov.Valor);
            Assert.Equal(conta.Id, capturedMov.ContaId);

            Assert.NotNull(capturedIdemp);
            Assert.Equal(chave, capturedIdemp.ChaveIdempotencia);
            Assert.False(string.IsNullOrWhiteSpace(capturedIdemp.Request));
        }

        [Fact]
        public async Task Handle_HappyPath_When_NumeroContaDestino_Provided_Uses_GetByNumeroAsync()
        {
            // Arrange
            var chave = Guid.NewGuid();
            var contaLogin = ContaCorrenteFaker.ContaValida();
            var destinoNumero = 12345;
            //var contaDestinoId = Guid.NewGuid();

            var mockIdem = new Mock<IIdempotenciaRepository>();
            mockIdem.Setup(r => r.GetAsync(chave)).ReturnsAsync((Idempotencia?)null);

            var contaDestino = ContaCorrenteFaker.ContaValida();
            contaDestino.Numero = destinoNumero;

            var mockConta = new Mock<IContaRepository>();
            mockConta.Setup(c => c.GetByNumeroAsync(destinoNumero)).ReturnsAsync(contaDestino);
            mockConta.Setup(c => c.GetAsync(contaLogin.Id)).ReturnsAsync(contaLogin);

            var mockMov = new Mock<IMovimentoRepository>();
            var mockIdemRepo = mockIdem;

            var handler = new MovimentarValoresHandler(
                CreateHttpAccessorWithContaId(contaLogin.Id),
                mockConta.Object,
                mockMov.Object,
                mockIdemRepo.Object);

            Movimento? capturedMov = null;
            mockMov.Setup(m => m.CreateAsync(It.IsAny<Movimento>()))
                   .Callback<Movimento>(m => capturedMov = m)
                   .ReturnsAsync((Movimento m) => m);

            var command = new MovimentarValoresCommand(destinoNumero, 50m, 'D', chave);

            // Act
            await handler.Handle(command, CancellationToken.None);

            // Assert
            mockMov.Verify(m => m.CreateAsync(It.IsAny<Movimento>()), Times.Once);
            Assert.NotNull(capturedMov);
            Assert.Equal(contaDestino.Id, capturedMov.ContaId);
        }
    }
}
