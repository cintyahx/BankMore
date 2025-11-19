using FluentValidation;
using Miotto.BankMore.Application.Commands;
using Miotto.BankMore.Application.Resources;
using Miotto.BankMore.Domain.Interfaces.Repositories;

namespace Miotto.BankMore.Application.Validators
{
    public class InativarContaValidator : AbstractValidator<InativarContaCommand>
    {
        public InativarContaValidator(IContaRepository contaRepository)
        {
            RuleFor(x => x.ContaId)
                .NotNull().WithMessage(string.Format(ValidationResource.RequiredField, FieldResource.Account))
                .NotEmpty().WithMessage(string.Format(ValidationResource.RequiredField, FieldResource.Account))
                .MustAsync(async (x, _) =>
                {
                    var conta = await contaRepository.GetAsync(x);
                    if (conta is null || !conta.IsActive)
                        return false;
                    return true;
                })
                    .WithMessage(ValidationResource.ExistingAccount);

        }
    }
}
