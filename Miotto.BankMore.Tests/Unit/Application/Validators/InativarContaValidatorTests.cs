using Miotto.BankMore.Application.Commands;
using Miotto.BankMore.Application.Validators;
using Miotto.BankMore.Domain.Entities;
using Miotto.BankMore.Domain.Interfaces.Repositories;
using Moq;

namespace Miotto.BankMore.Tests.Unit.Application.Validators
{
    public class InativarContaValidatorTests
    {
        private InativarContaCommand BuildCommand(Guid id) =>
            new InativarContaCommand(id, "pass");

        [Fact]
        public async Task ValidateAsync_When_ContaId_IsEmpty_Fails()
        {
            // Arrange
            var mockRepo = new Mock<IContaRepository>();
            var validator = new InativarContaValidator(mockRepo.Object);
            var command = BuildCommand(Guid.Empty);

            // Act
            var result = await validator.ValidateAsync(command);

            // Assert
            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e => e.PropertyName == nameof(InativarContaCommand.ContaId));
        }

        [Fact]
        public async Task ValidateAsync_When_Conta_NotFound_Fails()
        {
            // Arrange
            var id = Guid.NewGuid();
            var mockRepo = new Mock<IContaRepository>();
            mockRepo.Setup(r => r.GetAsync(id)).ReturnsAsync((ContaCorrente?)null);

            var validator = new InativarContaValidator(mockRepo.Object);
            var command = BuildCommand(id);

            // Act
            var result = await validator.ValidateAsync(command);

            // Assert
            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e => e.PropertyName == nameof(InativarContaCommand.ContaId));
        }

        [Fact]
        public async Task ValidateAsync_When_Conta_IsInactive_Fails()
        {
            // Arrange
            var id = Guid.NewGuid();
            var conta = new ContaCorrente { Id = id, IsActive = false };
            var mockRepo = new Mock<IContaRepository>();
            mockRepo.Setup(r => r.GetAsync(id)).ReturnsAsync(conta);

            var validator = new InativarContaValidator(mockRepo.Object);
            var command = BuildCommand(id);

            // Act
            var result = await validator.ValidateAsync(command);

            // Assert
            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e => e.PropertyName == nameof(InativarContaCommand.ContaId));
        }

        [Fact]
        public async Task ValidateAsync_When_Conta_IsActive_Passes()
        {
            // Arrange
            var id = Guid.NewGuid();
            var conta = new ContaCorrente { Id = id, IsActive = true };
            var mockRepo = new Mock<IContaRepository>();
            mockRepo.Setup(r => r.GetAsync(id)).ReturnsAsync(conta);

            var validator = new InativarContaValidator(mockRepo.Object);
            var command = BuildCommand(id);

            // Act
            var result = await validator.ValidateAsync(command);

            // Assert
            Assert.True(result.IsValid);
        }
    }
}
