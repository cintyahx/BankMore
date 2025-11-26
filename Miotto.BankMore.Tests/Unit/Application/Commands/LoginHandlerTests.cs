using Miotto.BankMore.Application.Commands;
using Miotto.BankMore.Application.Commands.Handlers;
using Miotto.BankMore.Application.Resources;
using Miotto.BankMore.Domain.Entities;
using Miotto.BankMore.Domain.Interfaces;
using Miotto.BankMore.Domain.Interfaces.Repositories;
using Moq;

namespace Miotto.BankMore.Tests.Unit.Application.Commands
{
    public class LoginHandlerTests
    {
        [Fact]
        public async Task Handle_WithValidCpf_ReturnsToken()
        {
            // Arrange
            var password = "Password#1";

            var user = new Usuario("Name", "00588119075", password);
            var conta = new ContaCorrente()
            { UserId = user.Id };

            var mockUsuarioRepo = new Mock<IUsuarioRepository>();
            var mockContaRepo = new Mock<IContaRepository>();
            var mockTokenService = new Mock<ITokenService>();

            mockUsuarioRepo.Setup(r => r.GetByCpfAsync(It.IsAny<string>())).ReturnsAsync(user);
            mockContaRepo.Setup(r => r.GetByUserIdAsync(user.Id)).ReturnsAsync(conta);

            mockTokenService.Setup(t => t.GenerateToken(user.Id, conta.Id)).Returns("token-123");

            var handler = new LoginHandler(mockUsuarioRepo.Object, mockContaRepo.Object, mockTokenService.Object);

            var command = new LoginCommand("00588119075", password);

            // Act
            var token = await handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.Equal("token-123", token);
            mockTokenService.Verify(t => t.GenerateToken(user.Id, conta.Id), Times.Once);
        }

        [Fact]
        public async Task Handle_WithValidNumeroConta_ReturnsToken()
        {
            // Arrange
            var password = "Password#2";

            var user = new Usuario("Name", "60566330040", password);
            var conta = new ContaCorrente()
            {
                UserId = user.Id,
                Numero = 12345
            };

            var mockUsuarioRepo = new Mock<IUsuarioRepository>();
            var mockContaRepo = new Mock<IContaRepository>();
            var mockTokenService = new Mock<ITokenService>();

            mockUsuarioRepo.Setup(r => r.GetByCpfAsync(It.IsAny<string>())).ReturnsAsync((Usuario?)null);
            mockContaRepo.Setup(r => r.GetByNumeroAsync(It.IsAny<int>())).ReturnsAsync(conta);
            mockUsuarioRepo.Setup(r => r.GetAsync(conta.Id)).ReturnsAsync(user);

            mockTokenService.Setup(t => t.GenerateToken(user.Id, conta.Id)).Returns("token-456");

            var handler = new LoginHandler(mockUsuarioRepo.Object, mockContaRepo.Object, mockTokenService.Object);

            var command = new LoginCommand(conta.Numero.ToString(), password);

            // Act
            var token = await handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.Equal("token-456", token);
            mockTokenService.Verify(t => t.GenerateToken(user.Id, conta.Id), Times.Once);
        }

        [Fact]
        public async Task Handle_WhenUserOrContaMissing_ThrowsUnauthorizedAccessException()
        {
            // Arrange
            var mockUsuarioRepo = new Mock<IUsuarioRepository>();
            var mockContaRepo = new Mock<IContaRepository>();
            var mockTokenService = new Mock<ITokenService>();

            mockUsuarioRepo.Setup(r => r.GetByCpfAsync(It.IsAny<string>())).ReturnsAsync((Usuario?)null);
            mockContaRepo.Setup(r => r.GetByNumeroAsync(It.IsAny<int>())).ReturnsAsync((ContaCorrente?)null);

            var handler = new LoginHandler(mockUsuarioRepo.Object, mockContaRepo.Object, mockTokenService.Object);

            var command = new LoginCommand("doesnotexist", "any");

            // Act & Assert
            var ex = await Assert.ThrowsAsync<UnauthorizedAccessException>(() => handler.Handle(command, CancellationToken.None));
            Assert.Equal(string.Format(ValidationResource.Incorrect, FieldResource.Identification), ex.Message);
        }

        [Fact]
        public async Task Handle_WhenUserIsInactive_ThrowsUnauthorizedAccessException()
        {
            // Arrange
            var password = "Password#3";

            var user = new Usuario("Name", "05109636095", password);
            user.IsActive = false;
            var conta = new ContaCorrente()
            { UserId = user.Id };

            var mockUsuarioRepo = new Mock<IUsuarioRepository>();
            var mockContaRepo = new Mock<IContaRepository>();
            var mockTokenService = new Mock<ITokenService>();

            mockUsuarioRepo.Setup(r => r.GetByCpfAsync(It.IsAny<string>())).ReturnsAsync(user);
            mockContaRepo.Setup(r => r.GetByUserIdAsync(user.Id)).ReturnsAsync(conta);

            var handler = new LoginHandler(mockUsuarioRepo.Object, mockContaRepo.Object, mockTokenService.Object);

            var command = new LoginCommand("05109636095", password);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<UnauthorizedAccessException>(() => handler.Handle(command, CancellationToken.None));
            Assert.Equal(string.Format(ValidationResource.Inactive, FieldResource.User), ex.Message);
        }

        [Fact]
        public async Task Handle_WhenPasswordInvalid_ThrowsUnauthorizedAccessException()
        {
            // Arrange
            var correctPassword = "Correct#4";
            var wrongPassword = "Wrong#4";

            var user = new Usuario("Name", "24828091009", correctPassword);
            var conta = new ContaCorrente()
            { UserId = user.Id };

            var mockUsuarioRepo = new Mock<IUsuarioRepository>();
            var mockContaRepo = new Mock<IContaRepository>();
            var mockTokenService = new Mock<ITokenService>();

            mockUsuarioRepo.Setup(r => r.GetByCpfAsync(It.IsAny<string>())).ReturnsAsync(user);
            mockContaRepo.Setup(r => r.GetByUserIdAsync(user.Id)).ReturnsAsync(conta);

            var handler = new LoginHandler(mockUsuarioRepo.Object, mockContaRepo.Object, mockTokenService.Object);

            var command = new LoginCommand("24828091009", wrongPassword);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<UnauthorizedAccessException>(() => handler.Handle(command, CancellationToken.None));
            Assert.Equal(string.Format(ValidationResource.NotMatch, FieldResource.Password), ex.Message);
        }
    }
}
