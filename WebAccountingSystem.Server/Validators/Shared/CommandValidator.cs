using AccountingSystem.DTOs;
using FluentValidation;

namespace WebAccountingSystem.Server.Validators.Shared
{
    public sealed class CommandValidator : AbstractValidator<BaseCommand>
    {
        public CommandValidator()
        {
            RuleFor(x => x.Notes).MaximumLength(500).WithMessage("لا يمكن أن تتجاوز الملاحظات 500 حرف.");
        }
    }
}