using Miotto.BankMore.Application.Commands;
using Miotto.BankMore.Application.Commands.Handlers;
using Miotto.BankMore.Domain.Entities;
using Miotto.BankMore.Domain.Interfaces.Repositories;
using Moq;
using System.Text.Json;

namespace Miotto.BankMore.Tests.Unit.Application.Commands
{
    public class CreateContaHandlerTests
    {
        [Fact]
        public async Task Handle_When_IdempotenciaExists_Returns_StoredGuid_And_DoesNotCreate()
        {
            // Arrange
            var existingGuid = Guid.NewGuid();
            var idempotencia = new Idempotencia
            {
                ChaveIdempotencia = Guid.NewGuid(),
                Response = JsonSerializer.Serialize(existingGuid),
                Request = "{}"
            };

            var mockContaRepo = new Mock<IContaRepository>();
            var mockUsuarioRepo = new Mock<IUsuarioRepository>();
            var mockIdemRepo = new Mock<IIdempotenciaRepository>();

            mockIdemRepo.Setup(r => r.GetAsync(It.IsAny<Guid>()))
                        .ReturnsAsync(idempotencia);

            var handler = new CreateContaHandler(mockContaRepo.Object, mockUsuarioRepo.Object, mockIdemRepo.Object);

            var command = new CreateContaCommand(
                "Any",
                "123",
                "Password1A",
                idempotencia.ChaveIdempotencia);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.Equal(existingGuid, result);
            mockUsuarioRepo.Verify(r => r.GetByCpfAsync(It.IsAny<string>()), Times.Never);
            mockUsuarioRepo.Verify(r => r.CreateAsync(It.IsAny<Usuario>()), Times.Never);
            mockContaRepo.Verify(r => r.CreateAsync(It.IsAny<ContaCorrente>()), Times.Never);
            mockIdemRepo.Verify(r => r.CreateAsync(It.IsAny<Idempotencia>()), Times.Never);
        }

        [Fact]
        public async Task Handle_When_UserAlreadyExists_Throws_InvalidOperationException()
        {
            // Arrange
            var chave = Guid.NewGuid();
            var existingUser = new Usuario("name", "123", "pwd");

            var mockContaRepo = new Mock<IContaRepository>();
            var mockUsuarioRepo = new Mock<IUsuarioRepository>();
            var mockIdemRepo = new Mock<IIdempotenciaRepository>();

            mockIdemRepo.Setup(r => r.GetAsync(It.IsAny<Guid>()))
                        .ReturnsAsync((Idempotencia?)null);

            mockUsuarioRepo.Setup(r => r.GetByCpfAsync(It.IsAny<string>()))
                           .ReturnsAsync(existingUser);

            var handler = new CreateContaHandler(mockContaRepo.Object, mockUsuarioRepo.Object, mockIdemRepo.Object);

            var command = new CreateContaCommand(
                "Any",
                "123",
                "Password1A",
                chave);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => handler.Handle(command, CancellationToken.None));
            Assert.Equal("USER_ALREADY_EXISTS", ex.Message);

            mockUsuarioRepo.Verify(r => r.CreateAsync(It.IsAny<Usuario>()), Times.Never);
            mockContaRepo.Verify(r => r.CreateAsync(It.IsAny<ContaCorrente>()), Times.Never);
            mockIdemRepo.Verify(r => r.CreateAsync(It.IsAny<Idempotencia>()), Times.Never);
        }

        [Fact]
        public async Task Handle_When_NoIdempotenciaAnd_UserNotExists_CreatesUserContaAndIdempotencia_AndReturnsContaId()
        {
            // Arrange
            var chave = Guid.NewGuid();

            var mockContaRepo = new Mock<IContaRepository>();
            var mockUsuarioRepo = new Mock<IUsuarioRepository>();
            var mockIdemRepo = new Mock<IIdempotenciaRepository>();

            mockIdemRepo.Setup(r => r.GetAsync(It.IsAny<Guid>()))
                        .ReturnsAsync((Idempotencia?)null);

            mockUsuarioRepo.Setup(r => r.GetByCpfAsync(It.IsAny<string>()))
                           .ReturnsAsync((Usuario?)null);

            // When CreateAsync is called for Usuario, return the same object with an Id set
            mockUsuarioRepo.Setup(r => r.CreateAsync(It.IsAny<Usuario>()))
                           .ReturnsAsync(new Usuario());

            // For Conta, return the same conta instance provided
            mockContaRepo.Setup(r => r.CreateAsync(It.IsAny<ContaCorrente>()))
                         .ReturnsAsync(new ContaCorrente());

            Idempotencia capturedIdempotencia = null!;
            mockIdemRepo.Setup(r => r.CreateAsync(It.IsAny<Idempotencia>()))
                        .Callback<Idempotencia>(i => capturedIdempotencia = i)
                        .ReturnsAsync((Idempotencia i) => i);

            var handler = new CreateContaHandler(mockContaRepo.Object, mockUsuarioRepo.Object, mockIdemRepo.Object);

            var command = new CreateContaCommand(
                "New User",
                "99999999999",
                "Password1A",
                chave);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            // Conta creation should have been called and returned id should match created conta id
            mockUsuarioRepo.Verify(r => r.CreateAsync(It.IsAny<Usuario>()), Times.Once);
            mockContaRepo.Verify(r => r.CreateAsync(It.IsAny<ContaCorrente>()), Times.Once);
            mockIdemRepo.Verify(r => r.CreateAsync(It.IsAny<Idempotencia>()), Times.Once);

            Assert.NotEqual(Guid.Empty, result);

            // Idempotencia recorded response must serialize the same Guid
            Assert.NotNull(capturedIdempotencia);
            var responseGuid = JsonSerializer.Deserialize<Guid>(capturedIdempotencia.Response);
            Assert.Equal(result, responseGuid);

            // The created conta passed to repo should have UserId equal to the created user Id
            mockContaRepo.Verify(r => r.CreateAsync(It.Is<ContaCorrente>(c => c.UserId != Guid.Empty)), Times.Once);
        }
    }
}
