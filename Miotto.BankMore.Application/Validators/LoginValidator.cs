using FluentValidation;
using Miotto.BankMore.Application.Commands;
using Miotto.BankMore.Application.Resources;

namespace Miotto.BankMore.Application.Validators
{
    public class LoginValidator : AbstractValidator<LoginCommand>
    {
        public LoginValidator()
        {
            RuleFor(x => x.Identification)
                .NotNull().WithMessage(string.Format(ValidationResource.RequiredField, FieldResource.Identification))
                .NotEmpty().WithMessage(string.Format(ValidationResource.RequiredField, FieldResource.Identification));

            RuleFor(x => x.Password)
                .NotNull().WithMessage(string.Format(ValidationResource.RequiredField, FieldResource.Password))
                .NotEmpty().WithMessage(string.Format(ValidationResource.RequiredField, FieldResource.Password))
                .MinimumLength(8).WithMessage(string.Format(ValidationResource.MaxLength, FieldResource.Password, 8))
                .MaximumLength(100).WithMessage(string.Format(ValidationResource.MinLength, FieldResource.Password, 100));
        }
    }
}
