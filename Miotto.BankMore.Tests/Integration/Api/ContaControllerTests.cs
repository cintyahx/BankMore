using MediatR;
using Microsoft.AspNetCore.Mvc;
using Miotto.BankMore.Api.Controllers;
using Miotto.BankMore.Application.Commands;
using Miotto.BankMore.Application.Queries;
using Moq;

namespace Miotto.BankMore.Tests.Integration.Api
{
    public class ContaControllerTests
    {
        [Fact]
        public async Task Create_ReturnsCreated_WithContaId()
        {
            // Arrange
            var expectedId = Guid.NewGuid();
            var mockMediator = new Mock<IMediator>();
            mockMediator
                .Setup(m => m.Send(It.IsAny<CreateContaCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedId);

            var controller = new ContaController(mockMediator.Object);

            var command = new CreateContaCommand("Name", "12345678901", "Password1A", Guid.NewGuid());

            // Act
            var result = await controller.Create(command);

            // Assert
            var created = Assert.IsType<CreatedResult>(result);
            Assert.Equal(nameof(controller.Create), created.Location);
            // created.Value is an anonymous object new { contaId }
            var value = created.Value!;
            var contaIdProp = value.GetType().GetProperty("contaId");
            Assert.NotNull(contaIdProp);
            Assert.Equal(expectedId, contaIdProp!.GetValue(value));
            mockMediator.Verify(m => m.Send(command, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Inativar_ReturnsNoContent_And_InvokesMediator()
        {
            // Arrange
            var mockMediator = new Mock<IMediator>();

            var controller = new ContaController(mockMediator.Object);
            var command = new InativarContaCommand(Guid.NewGuid(), "Password1A");

            // Act
            var result = await controller.Inativar(command);

            // Assert
            Assert.IsType<NoContentResult>(result);
            mockMediator.Verify(m => m.Send(command, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task ObterSaldo_ReturnsOk_WithResponse()
        {
            // Arrange
            var expectedResponse = new ObterSaldoResponse
            {
                NumeroConta = 123,
                NomeTitular = "John",
                SaldoAtual = 50.5m,
                DataConsulta = DateTime.UtcNow
            };

            var mockMediator = new Mock<IMediator>();
            mockMediator
                .Setup(m => m.Send(It.IsAny<ObterSaldoQuery>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedResponse);

            var controller = new ContaController(mockMediator.Object);

            // Act
            var result = await controller.ObterSaldo();

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Same(expectedResponse, ok.Value);
            mockMediator.Verify(m => m.Send(It.IsAny<ObterSaldoQuery>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task MovimentarValores_ReturnsNoContent_And_InvokesMediator()
        {
            // Arrange
            var mockMediator = new Mock<IMediator>();

            var controller = new ContaController(mockMediator.Object);
            var command = new MovimentarValoresCommand(null, 10m, 'D', Guid.NewGuid());

            // Act
            var result = await controller.MovimentarValores(command);

            // Assert
            Assert.IsType<NoContentResult>(result);
            mockMediator.Verify(m => m.Send(command, It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
