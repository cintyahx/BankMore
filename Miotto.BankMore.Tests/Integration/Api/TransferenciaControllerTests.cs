using MediatR;
using Microsoft.AspNetCore.Mvc;
using Miotto.BankMore.Api.Controllers;
using Miotto.BankMore.Application.Commands;
using Moq;

namespace Miotto.BankMore.Tests.Integration.Api
{
    public class TransferenciaControllerTests
    {
        [Fact]
        public async Task Transferir_ReturnsNoContent_And_CallsMediator()
        {
            // Arrange
            var mockMediator = new Mock<IMediator>();

            var controller = new TransferenciaController(mockMediator.Object);

            var command = new TransferirValoresCommand(123, 100m, Guid.NewGuid());

            // Act
            var result = await controller.Transferir(command);

            // Assert
            Assert.IsType<NoContentResult>(result);
            mockMediator.Verify(m => m.Send(command, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Transferir_WhenMediatorThrows_PropagatesException()
        {
            // Arrange
            var mockMediator = new Mock<IMediator>();
            mockMediator
                .Setup(m => m.Send(It.IsAny<TransferirValoresCommand>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidOperationException("INVALID_ACCOUNT"));

            var controller = new TransferenciaController(mockMediator.Object);

            var command = new TransferirValoresCommand(999, 1m, Guid.NewGuid());

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => controller.Transferir(command));
            mockMediator.Verify(m => m.Send(command, It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
