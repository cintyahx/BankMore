using MediatR;
using Microsoft.AspNetCore.Mvc;
using Miotto.BankMore.Api.Controllers;
using Miotto.BankMore.Application.Commands;
using Moq;
using System.Reflection;

namespace Miotto.BankMore.Tests.Integration.Api
{
    public class AuthControllerTests
    {
        [Fact]
        public async Task Login_ReturnsOk_When_MediatorReturnsToken()
        {
            // Arrange
            var expectedToken = "token-123";
            var mockMediator = new Mock<IMediator>();
            mockMediator
                .Setup(m => m.Send(It.IsAny<LoginCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedToken);

            var controller = new AuthController(mockMediator.Object);

            var command = new LoginCommand("id", "Password1");

            // Act
            var result = await controller.Login(command);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            var value = ok.Value!;
            var tokenProp = value.GetType().GetProperty("token", BindingFlags.Public | BindingFlags.Instance);
            Assert.NotNull(tokenProp);
            Assert.Equal(expectedToken, tokenProp!.GetValue(value));
            mockMediator.Verify(m => m.Send(command, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Theory]
        [InlineData(default)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task Login_ReturnsUnauthorized_When_MediatorReturnsEmptyOrWhitespace(string mediatorReturn)
        {
            // Arrange
            var mockMediator = new Mock<IMediator>();
            mockMediator
                .Setup(m => m.Send(It.IsAny<LoginCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(mediatorReturn);

            var controller = new AuthController(mockMediator.Object);

            var command = new LoginCommand("id", "Password1");

            // Act
            var result = await controller.Login(command);

            // Assert
            var unauthorized = Assert.IsType<UnauthorizedObjectResult>(result);
            var value = unauthorized.Value!;
            var messageProp = value.GetType().GetProperty("message", BindingFlags.Public | BindingFlags.Instance);
            var typeProp = value.GetType().GetProperty("type", BindingFlags.Public | BindingFlags.Instance);
            Assert.NotNull(messageProp);
            Assert.NotNull(typeProp);
            Assert.Equal("Usuário ou senha incorretos", messageProp!.GetValue(value));
            Assert.Equal("USER_UNAUTHORIZED", typeProp!.GetValue(value));
            mockMediator.Verify(m => m.Send(command, It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
