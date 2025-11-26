using Bogus;
using Bogus.Extensions.Brazil;
using Miotto.BankMore.Application.Commands;
using Miotto.BankMore.Application.Validators;
using Miotto.BankMore.Domain.Entities;
using Miotto.BankMore.Domain.Interfaces.Repositories;
using Moq;

namespace Miotto.BankMore.Tests.Unit.Application.Validators
{
    public class CreateContaValidatorTests
    {
        private CreateContaCommand BuildValidCommand()
        {
            var faker = new Faker("pt_BR");
            return new CreateContaCommand(faker.Person.FullName,
                faker.Person.Cpf(false),
                faker.Internet.Password(),
                faker.Random.Guid());
        }
        private CreateContaCommand BuildValidCommandWithCpf(string cpf)
        {
            var faker = new Faker("pt_BR");
            return new CreateContaCommand(faker.Person.FullName,
                cpf,
                faker.Internet.Password(),
                faker.Random.Guid());
        }

        private CreateContaCommand BuildValidCommandWithName(string nome)
        {
            var faker = new Faker("pt_BR");
            return new CreateContaCommand(nome,
                faker.Person.Cpf(false),
                faker.Internet.Password(),
                faker.Random.Guid());
        }
        private CreateContaCommand BuildValidCommandWithPass(string pass)
        {
            var faker = new Faker("pt_BR");
            return new CreateContaCommand(faker.Person.FullName,
                faker.Person.Cpf(false),
                pass,
                faker.Random.Guid());
        }
        private CreateContaCommand BuildValidCommandWithKey(Guid key)
        {
            var faker = new Faker("pt_BR");
            return new CreateContaCommand(faker.Person.FullName,
                faker.Person.Cpf(false),
                faker.Internet.Password(),
                key);
        }

        [Fact]
        public async Task ValidateAsync_AllValid_Passes()
        {
            // Arrange
            var command = BuildValidCommand();

            var mockUsuarioRepo = new Mock<IUsuarioRepository>();
            var existingUser = new Usuario(command.Nome, command.Cpf, command.Password);
            mockUsuarioRepo.Setup(r => r.GetByCpfAsync(command.Cpf)).ReturnsAsync(existingUser);

            var validator = new CreateContaValidator(mockUsuarioRepo.Object);

            // Act
            var result = await validator.ValidateAsync(command);

            // Assert
            Assert.True(result.IsValid);
        }

        [Fact]
        public async Task ValidateAsync_Nome_Empty_Fails()
        {
            var command = BuildValidCommandWithName("");

            var mockUsuarioRepo = new Mock<IUsuarioRepository>();
            mockUsuarioRepo.Setup(r => r.GetByCpfAsync(It.IsAny<string>())).ReturnsAsync(new Usuario());

            var validator = new CreateContaValidator(mockUsuarioRepo.Object);

            var result = await validator.ValidateAsync(command);

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateContaCommand.Nome));
        }

        [Fact]
        public async Task ValidateAsync_Nome_TooLong_Fails()
        {
            var command = BuildValidCommandWithName(new string('A', 101));

            var mockUsuarioRepo = new Mock<IUsuarioRepository>();
            mockUsuarioRepo.Setup(r => r.GetByCpfAsync(It.IsAny<string>())).ReturnsAsync(new Usuario());

            var validator = new CreateContaValidator(mockUsuarioRepo.Object);

            var result = await validator.ValidateAsync(command);

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateContaCommand.Nome));
        }

        [Fact]
        public async Task ValidateAsync_Cpf_Empty_Fails()
        {
            var command = BuildValidCommandWithCpf("");

            var mockUsuarioRepo = new Mock<IUsuarioRepository>();
            mockUsuarioRepo.Setup(r => r.GetByCpfAsync(It.IsAny<string>())).ReturnsAsync((Usuario?)null);

            var validator = new CreateContaValidator(mockUsuarioRepo.Object);

            var result = await validator.ValidateAsync(command);

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateContaCommand.Cpf));
        }

        [Fact]
        public async Task ValidateAsync_Cpf_TooLong_Fails()
        {
            var command = BuildValidCommandWithCpf(new string('1', 12));

            var mockUsuarioRepo = new Mock<IUsuarioRepository>();
            mockUsuarioRepo.Setup(r => r.GetByCpfAsync(It.IsAny<string>())).ReturnsAsync((Usuario?)null);

            var validator = new CreateContaValidator(mockUsuarioRepo.Object);

            var result = await validator.ValidateAsync(command);

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateContaCommand.Cpf));
        }

        [Fact]
        public async Task ValidateAsync_Cpf_MustAsync_ReturnsFalse_When_UserMissing()
        {
            var command = BuildValidCommand();

            var mockUsuarioRepo = new Mock<IUsuarioRepository>();
            mockUsuarioRepo.Setup(r => r.GetByCpfAsync(command.Cpf)).ReturnsAsync((Usuario?)null);

            var validator = new CreateContaValidator(mockUsuarioRepo.Object);

            var result = await validator.ValidateAsync(command);

            // The MustAsync returns false when user is null -> validation fails
            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateContaCommand.Cpf));
        }

        [Fact]
        public async Task ValidateAsync_Cpf_MustAsync_ReturnsFalse_When_UserInactive()
        {
            var command = BuildValidCommand();

            var mockUsuarioRepo = new Mock<IUsuarioRepository>();
            var inactiveUser = new Usuario("x", command.Cpf, command.Password) { IsActive = false };
            mockUsuarioRepo.Setup(r => r.GetByCpfAsync(command.Cpf)).ReturnsAsync(inactiveUser);

            var validator = new CreateContaValidator(mockUsuarioRepo.Object);

            var result = await validator.ValidateAsync(command);

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateContaCommand.Cpf));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public async Task ValidateAsync_Password_NullOrEmpty_Fails(string password)
        {
            var command = BuildValidCommandWithPass(password);

            var mockUsuarioRepo = new Mock<IUsuarioRepository>();
            mockUsuarioRepo.Setup(r => r.GetByCpfAsync(It.IsAny<string>())).ReturnsAsync(new Usuario());

            var validator = new CreateContaValidator(mockUsuarioRepo.Object);

            var result = await validator.ValidateAsync(command);

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateContaCommand.Password));
        }

        [Theory]
        [InlineData("short1A")]     // 7 chars
        [InlineData("alllowercase1")] // no upper
        [InlineData("ALLUPPERCASE1")] // no lower
        [InlineData("NoDigitsHere")]  // no digit
        public async Task ValidateAsync_Password_PatternOrLength_Fails(string password)
        {
            var command = BuildValidCommandWithPass(password);

            var mockUsuarioRepo = new Mock<IUsuarioRepository>();
            mockUsuarioRepo.Setup(r => r.GetByCpfAsync(It.IsAny<string>())).ReturnsAsync(new Usuario());

            var validator = new CreateContaValidator(mockUsuarioRepo.Object);

            var result = await validator.ValidateAsync(command);

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateContaCommand.Password));
        }

        [Fact]
        public async Task ValidateAsync_ChaveIdempotencia_Empty_Fails()
        {
            var command = BuildValidCommandWithKey(Guid.Empty);

            var mockUsuarioRepo = new Mock<IUsuarioRepository>();
            mockUsuarioRepo.Setup(r => r.GetByCpfAsync(It.IsAny<string>())).ReturnsAsync(new Usuario { IsActive = true });

            var validator = new CreateContaValidator(mockUsuarioRepo.Object);

            var result = await validator.ValidateAsync(command);

            // empty Guid considered invalid by the NotEmpty rule
            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateContaCommand.ChaveIdempotencia));
        }
    }
}
