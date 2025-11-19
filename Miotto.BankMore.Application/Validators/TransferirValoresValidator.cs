using FluentValidation;
using Miotto.BankMore.Application.Commands;
using Miotto.BankMore.Application.Resources;

namespace Miotto.BankMore.Application.Validators
{
    public class TransferirValoresValidator : AbstractValidator<TransferirValoresCommand>
    {
        public TransferirValoresValidator()
        {
            RuleFor(x => x.NumeroContaDestino)
                .GreaterThan(0).WithMessage(string.Format(ValidationResource.RequiredField, FieldResource.AccountNumber));

            RuleFor(x => x.Valor)
                .GreaterThan(0).WithMessage(string.Format(ValidationResource.MustBeValid, FieldResource.Value));

            RuleFor(x => x.ChaveIdempotencia)
                .NotNull().WithMessage(string.Format(ValidationResource.RequiredField, FieldResource.IdempotenceKey))
                .NotEmpty().WithMessage(string.Format(ValidationResource.RequiredField, FieldResource.IdempotenceKey));
        }
    }
}
