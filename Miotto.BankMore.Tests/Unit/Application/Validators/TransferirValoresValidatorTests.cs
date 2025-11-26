using Miotto.BankMore.Application.Commands;
using Miotto.BankMore.Application.Validators;

namespace Miotto.BankMore.Tests.Unit.Application.Validators
{
    public class TransferirValoresValidatorTests
    {
        private TransferirValoresValidator CreateValidator() => new TransferirValoresValidator();

        [Fact]
        public async Task ValidateAsync_WithValidCommand_Passes()
        {
            var validator = CreateValidator();
            var command = new TransferirValoresCommand(123, 150.50m, Guid.NewGuid());

            var result = await validator.ValidateAsync(command);

            Assert.True(result.IsValid);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-5)]
        public async Task ValidateAsync_NumeroContaDestino_NonPositive_Fails(int numero)
        {
            var validator = CreateValidator();
            var command = new TransferirValoresCommand(numero, 10m, Guid.NewGuid());

            var result = await validator.ValidateAsync(command);

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e => e.PropertyName == nameof(TransferirValoresCommand.NumeroContaDestino));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-100)]
        public async Task ValidateAsync_Valor_NonPositive_Fails(decimal valor)
        {
            var validator = CreateValidator();
            var command = new TransferirValoresCommand(123, valor, Guid.NewGuid());

            var result = await validator.ValidateAsync(command);

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e => e.PropertyName == nameof(TransferirValoresCommand.Valor));
        }

        [Fact]
        public async Task ValidateAsync_ChaveIdempotencia_EmptyGuid_Fails()
        {
            var validator = CreateValidator();
            var command = new TransferirValoresCommand(123, 10m, Guid.Empty);

            var result = await validator.ValidateAsync(command);

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e => e.PropertyName == nameof(TransferirValoresCommand.ChaveIdempotencia));
        }
    }
}
