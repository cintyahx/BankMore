using Microsoft.AspNetCore.Http;
using Miotto.BankMore.Application.Commands;
using Miotto.BankMore.Application.Commands.Handlers;
using Miotto.BankMore.Application.Resources;
using Miotto.BankMore.Domain;
using Miotto.BankMore.Domain.Entities;
using Miotto.BankMore.Domain.Interfaces.Repositories;
using Moq;
using System.Security.Claims;

namespace Miotto.BankMore.Tests.Unit.Application.Commands
{
    public class InativarContaHandlerTests
    {
        [Fact]
        public async Task Handle_When_PasswordIsValid_Calls_InactivateAsync()
        {
            // Arrange
            var contaId = Guid.NewGuid();
            var password = "Correct#123";

            var user = new Usuario("Name", "30872675033", password);

            var httpContext = new DefaultHttpContext();
            httpContext.User = new ClaimsPrincipal(new ClaimsIdentity(new[]
            {
                new Claim("userId", user.Id.ToString())
            }));

            var mockHttpAccessor = new Mock<IHttpContextAccessor>();
            mockHttpAccessor.Setup(a => a.HttpContext).Returns(httpContext);

            var mockUsuarioRepo = new Mock<IUsuarioRepository>();
            mockUsuarioRepo.Setup(r => r.GetAsync(user.Id)).ReturnsAsync(user);

            var mockContaRepo = new Mock<IContaRepository>();
            mockContaRepo.Setup(r => r.InactivateAsync(contaId)).Returns(Task.CompletedTask).Verifiable();

            var handler = new InativarContaHandler(mockContaRepo.Object, mockUsuarioRepo.Object, mockHttpAccessor.Object);

            var command = new InativarContaCommand(contaId, password);

            // Act
            await handler.Handle(command, CancellationToken.None);

            // Assert
            mockContaRepo.Verify(r => r.InactivateAsync(contaId), Times.Once);
        }

        [Fact]
        public async Task Handle_When_PasswordIsInvalid_Throws_UnauthorizedAccessException_And_DoesNot_Inactivate()
        {
            // Arrange
            var contaId = Guid.NewGuid();
            var correctPassword = "Correct#123";
            var wrongPassword = "Wrong#321";

            var user = new Usuario("Name", "85095683083", correctPassword);

            var httpContext = new DefaultHttpContext();
            httpContext.User = new ClaimsPrincipal(new ClaimsIdentity(new[]
            {
                new Claim("userId", user.Id.ToString())
            }));

            var mockHttpAccessor = new Mock<IHttpContextAccessor>();
            mockHttpAccessor.Setup(a => a.HttpContext).Returns(httpContext);

            var mockUsuarioRepo = new Mock<IUsuarioRepository>();
            mockUsuarioRepo.Setup(r => r.GetAsync(user.Id)).ReturnsAsync(user);

            var mockContaRepo = new Mock<IContaRepository>();

            var handler = new InativarContaHandler(mockContaRepo.Object, mockUsuarioRepo.Object, mockHttpAccessor.Object);

            var command = new InativarContaCommand(contaId, wrongPassword);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<UnauthorizedAccessException>(() => handler.Handle(command, CancellationToken.None));
            var expectedMessage = string.Format(ValidationResource.NotMatch, FieldResource.Password);
            Assert.Equal(expectedMessage, ex.Message);

            mockContaRepo.Verify(r => r.InactivateAsync(It.IsAny<Guid>()), Times.Never);
        }
    }
}
