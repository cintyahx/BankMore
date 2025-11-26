using Miotto.BankMore.Application.Commands;
using Miotto.BankMore.Application.Validators;

namespace Miotto.BankMore.Tests.Unit.Application.Validators
{
    public class LoginValidatorTests
    {
        private LoginValidator CreateValidator() => new LoginValidator();

        [Fact]
        public async Task ValidateAsync_WithValidCommand_Passes()
        {
            // Arrange
            var validator = CreateValidator();
            var command = new LoginCommand("user-or-cpf-or-account", "ValidPass1");

            // Act
            var result = await validator.ValidateAsync(command);

            // Assert
            Assert.True(result.IsValid);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public async Task ValidateAsync_Identification_NullOrEmpty_Fails(string identification)
        {
            // Arrange
            var validator = CreateValidator();
            var command = new LoginCommand(identification, "ValidPass1");

            // Act
            var result = await validator.ValidateAsync(command);

            // Assert
            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e => e.PropertyName == nameof(LoginCommand.Identification));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public async Task ValidateAsync_Password_NullOrEmpty_Fails(string password)
        {
            // Arrange
            var validator = CreateValidator();
            var command = new LoginCommand("some-id", password);

            // Act
            var result = await validator.ValidateAsync(command);

            // Assert
            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e => e.PropertyName == nameof(LoginCommand.Password));
        }

        [Fact]
        public async Task ValidateAsync_Password_TooShort_Fails()
        {
            // Arrange
            var validator = CreateValidator();
            var command = new LoginCommand("some-id", "Short1");

            // Act
            var result = await validator.ValidateAsync(command);

            // Assert
            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e => e.PropertyName == nameof(LoginCommand.Password));
        }

        [Fact]
        public async Task ValidateAsync_Password_TooLong_Fails()
        {
            // Arrange
            var validator = CreateValidator();
            var longPassword = new string('a', 101);
            var command = new LoginCommand("some-id", longPassword);

            // Act
            var result = await validator.ValidateAsync(command);

            // Assert
            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e => e.PropertyName == nameof(LoginCommand.Password));
        }
    }
}
