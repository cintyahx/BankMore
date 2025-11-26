using Microsoft.AspNetCore.Http;
using Miotto.BankMore.Application.Queries;
using Miotto.BankMore.Application.Queries.Handlers;
using Miotto.BankMore.Domain.Entities;
using Miotto.BankMore.Domain.Interfaces.Repositories;
using Miotto.BankMore.Tests.Fakers;
using Moq;
using System.Security.Claims;

namespace Miotto.BankMore.Tests.Unit.Application.Queries
{
    public class ObterSaldoHandlerTests
    {
        private static DefaultHttpContext CreateHttpContext(Guid userId, Guid contaId)
        {
            var ctx = new DefaultHttpContext();
            ctx.User = new ClaimsPrincipal(new ClaimsIdentity(new[]
            {
                new Claim("userId", userId.ToString()),
                new Claim("contaId", contaId.ToString())
            }));
            return ctx;
        }

        [Fact]
        public async Task Handle_ReturnsCorrectResponse_When_UserAndContaExist()
        {
            // Arrange
            var user = new Usuario("John Doe", "97950937033", "pwd");
            var conta = ContaCorrenteFaker.ContaValida();
            conta.UserId = user.Id;

            var mockUsuarioRepo = new Mock<IUsuarioRepository>();
            var mockContaRepo = new Mock<IContaRepository>();
            var mockAccessor = new Mock<IHttpContextAccessor>();

            mockUsuarioRepo.Setup(r => r.GetAsync(user.Id)).ReturnsAsync(user);
            mockContaRepo.Setup(r => r.GetAsync(conta.Id)).ReturnsAsync(conta);

            var httpContext = CreateHttpContext(user.Id, conta.Id);
            mockAccessor.Setup(a => a.HttpContext).Returns(httpContext);

            var handler = new ObterSaldoHandler(mockContaRepo.Object, mockAccessor.Object, mockUsuarioRepo.Object);

            var query = new ObterSaldoQuery();

            // Act
            var result = await handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(conta.Numero, result.NumeroConta);
            Assert.Equal(user.Nome, result.NomeTitular);
            Assert.Equal(conta.Saldo, result.SaldoAtual);
            Assert.True((DateTime.Now - result.DataConsulta) < TimeSpan.FromSeconds(5));
        }

        [Fact]
        public async Task Handle_ThrowsNullReferenceException_When_UserIsNull()
        {
            // Arrange
            var conta = ContaCorrenteFaker.ContaValida();

            var mockUsuarioRepo = new Mock<IUsuarioRepository>();
            var mockContaRepo = new Mock<IContaRepository>();
            var mockAccessor = new Mock<IHttpContextAccessor>();

            mockUsuarioRepo.Setup(r => r.GetAsync(conta.UserId)).ReturnsAsync((Usuario?)null);
            mockContaRepo.Setup(r => r.GetAsync(conta.Id)).ReturnsAsync(conta);

            var httpContext = CreateHttpContext(conta.UserId, conta.Id);
            mockAccessor.Setup(a => a.HttpContext).Returns(httpContext);

            var handler = new ObterSaldoHandler(mockContaRepo.Object, mockAccessor.Object, mockUsuarioRepo.Object);
            var query = new ObterSaldoQuery();

            // Act & Assert
            await Assert.ThrowsAsync<NullReferenceException>(() => handler.Handle(query, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_ThrowsNullReferenceException_When_ContaIsNull()
        {
            // Arrange
            var contaId = Guid.NewGuid();

            var user = new Usuario("Jane", "54473106012", "pwd");

            var mockUsuarioRepo = new Mock<IUsuarioRepository>();
            var mockContaRepo = new Mock<IContaRepository>();
            var mockAccessor = new Mock<IHttpContextAccessor>();

            mockUsuarioRepo.Setup(r => r.GetAsync(user.Id)).ReturnsAsync(user);
            mockContaRepo.Setup(r => r.GetAsync(contaId)).ReturnsAsync((ContaCorrente?)null);

            var httpContext = CreateHttpContext(user.Id, contaId);
            mockAccessor.Setup(a => a.HttpContext).Returns(httpContext);

            var handler = new ObterSaldoHandler(mockContaRepo.Object, mockAccessor.Object, mockUsuarioRepo.Object);
            var query = new ObterSaldoQuery();

            // Act & Assert
            await Assert.ThrowsAsync<NullReferenceException>(() => handler.Handle(query, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_ThrowsNullReferenceException_When_ClaimsMissing()
        {
            // Arrange
            var mockUsuarioRepo = new Mock<IUsuarioRepository>();
            var mockContaRepo = new Mock<IContaRepository>();
            var mockAccessor = new Mock<IHttpContextAccessor>();

            // HttpContext without the expected claims
            var ctx = new DefaultHttpContext();
            ctx.User = new ClaimsPrincipal(new ClaimsIdentity());
            mockAccessor.Setup(a => a.HttpContext).Returns(ctx);

            var handler = new ObterSaldoHandler(mockContaRepo.Object, mockAccessor.Object, mockUsuarioRepo.Object);
            var query = new ObterSaldoQuery();

            // Act & Assert - FindFirst(...).Value will cause NullReferenceException
            await Assert.ThrowsAsync<NullReferenceException>(() => handler.Handle(query, CancellationToken.None));
        }
    }
}
