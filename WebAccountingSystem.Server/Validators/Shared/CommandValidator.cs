using AccountingSystem.DTOs;
using FluentValidation;
using System.Linq.Expressions;

namespace WebAccountingSystem.Server.Validators.Shared
{
    public sealed class CommandValidator<T> : AbstractValidator<T> where T : BaseCommand
    {
        public CommandValidator(Expression<Func<T, string?>> notes)
        {
            RuleFor(notes).MaximumLength(500).WithMessage("لا يمكن أن تتجاوز الملاحظات 500 حرف.");
        }
    }
}
