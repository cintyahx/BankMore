using Miotto.BankMore.Application.Commands;
using Miotto.BankMore.Application.Validators;

namespace Miotto.BankMore.Tests.Unit.Application.Validators
{
    public class MovimentarValoresValidatorTests
    {
        private MovimentarValoresValidator CreateValidator() => new MovimentarValoresValidator();

        [Fact]
        public async Task ValidateAsync_WithValidCommand_Passes()
        {
            var validator = CreateValidator();
            var command = new MovimentarValoresCommand(1, 100m, 'D', Guid.NewGuid());

            var result = await validator.ValidateAsync(command);

            Assert.True(result.IsValid);
        }

        [Fact]
        public async Task ValidateAsync_Tipo_Default_Fails()
        {
            var validator = CreateValidator();
            var command = new MovimentarValoresCommand(1, 10m, default, Guid.NewGuid());

            var result = await validator.ValidateAsync(command);

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e => e.PropertyName == nameof(MovimentarValoresCommand.Tipo));
        }

        [Theory]
        [InlineData('X')]
        [InlineData(' ')]
        public async Task ValidateAsync_Tipo_InvalidValues_Fails(char invalidTipo)
        {
            var validator = CreateValidator();
            var command = new MovimentarValoresCommand(1, 10m, invalidTipo, Guid.NewGuid());

            var result = await validator.ValidateAsync(command);

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e => e.PropertyName == nameof(MovimentarValoresCommand.Tipo));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-5)]
        public async Task ValidateAsync_Valor_NonPositive_Fails(decimal valor)
        {
            var validator = CreateValidator();
            var command = new MovimentarValoresCommand(1, valor, 'D', Guid.NewGuid());

            var result = await validator.ValidateAsync(command);

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e => e.PropertyName == nameof(MovimentarValoresCommand.Valor));
        }

        [Fact]
        public async Task ValidateAsync_ChaveIdempotencia_EmptyGuid_Fails()
        {
            var validator = CreateValidator();
            var command = new MovimentarValoresCommand(1, 10m, 'D', Guid.Empty);

            var result = await validator.ValidateAsync(command);

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e => e.PropertyName == nameof(MovimentarValoresCommand.ChaveIdempotencia));
        }
    }
}
