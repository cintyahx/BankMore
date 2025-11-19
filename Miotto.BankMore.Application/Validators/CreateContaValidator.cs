using FluentValidation;
using Miotto.BankMore.Application.Commands;
using Miotto.BankMore.Application.Resources;
using Miotto.BankMore.Domain.Interfaces.Repositories;

namespace Miotto.BankMore.Application.Validators
{
    public class CreateContaValidator : AbstractValidator<CreateContaCommand>
    {
        public CreateContaValidator(IUsuarioRepository usuarioRepository)
        {
            RuleFor(x => x.Nome)
                .NotNull().WithMessage(string.Format(ValidationResource.RequiredField, FieldResource.Nome))
                .NotEmpty().WithMessage(string.Format(ValidationResource.RequiredField, FieldResource.Nome))
                .MaximumLength(100).WithMessage(string.Format(ValidationResource.MaxLength, FieldResource.Nome, 100));

            RuleFor(x => x.Cpf)
                .NotNull().WithMessage(string.Format(ValidationResource.RequiredField, FieldResource.Cpf))
                .NotEmpty().WithMessage(string.Format(ValidationResource.RequiredField, FieldResource.Cpf))
                .MaximumLength(11).WithMessage(string.Format(ValidationResource.MaxLength, FieldResource.Cpf, 11))
                .MustAsync(async (x, _) =>
                    {
                        var user = await usuarioRepository.GetByCpfAsync(x);
                        if(user is null || !user.IsActive)
                            return false;
                        return true;
                    })
                    .WithMessage(ValidationResource.ExistingAccount);

            RuleFor(x => x.Password)
                .NotNull().WithMessage(string.Format(ValidationResource.RequiredField, FieldResource.Password))
                .NotEmpty().WithMessage(string.Format(ValidationResource.RequiredField, FieldResource.Password))
                .MinimumLength(8).WithMessage(string.Format(ValidationResource.MaxLength, FieldResource.Password, 8))
                .MaximumLength(100).WithMessage(string.Format(ValidationResource.MinLength, FieldResource.Password, 100))
                .Matches(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{8,}$").WithMessage(ValidationResource.PassMustHave);

            RuleFor(x => x.ChaveIdempotencia)
                .NotNull().WithMessage(string.Format(ValidationResource.RequiredField, FieldResource.IdempotenceKey))
                .NotEmpty().WithMessage(string.Format(ValidationResource.RequiredField, FieldResource.IdempotenceKey));
        }
    }
}
