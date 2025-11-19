using FluentValidation;
using Miotto.BankMore.Application.Commands;
using Miotto.BankMore.Application.Resources;

namespace Miotto.BankMore.Application.Validators
{
    public class MovimentarValoresValidator : AbstractValidator<MovimentarValoresCommand>
    {
        public MovimentarValoresValidator()
        {
            RuleFor(x => x.Tipo)
                .NotEmpty().WithMessage(string.Format(ValidationResource.RequiredField, FieldResource.TransactionType))
                .Must(tipo =>
                {
                    char[] tiposValidos = ['C', 'D'];
                    return tiposValidos.Contains(tipo);
                });

            RuleFor(x => x.Valor)
                .GreaterThan(0).WithMessage(string.Format(ValidationResource.MustBeValid, FieldResource.Value));

            RuleFor(x => x.ChaveIdempotencia)
                .NotNull().WithMessage(string.Format(ValidationResource.RequiredField, FieldResource.IdempotenceKey))
                .NotEmpty().WithMessage(string.Format(ValidationResource.RequiredField, FieldResource.IdempotenceKey));
        }
    }
}
