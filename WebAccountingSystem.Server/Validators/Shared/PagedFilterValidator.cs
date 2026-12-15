using FluentValidation;
using WebAccountingSystem.Server.DTOs;

namespace WebAccountingSystem.Server.Validators.Shared
{
    public sealed class PagedFilterValidator : AbstractValidator<PagedFilterDto>
    {
        public PagedFilterValidator() : this(allowUnpaged: false) { }

        internal PagedFilterValidator(bool allowUnpaged)
        {
            RuleFor(x => x.Search).NotEmpty().WithMessage("لا يمكن أن يكون نص البحث فارغاً.")
                .When(x => x.Search is not null);

            RuleFor(x => x.Page).GreaterThan(0).WithMessage("يجب أن يكون رقم الصفحة أكبر من صفر.");

            RuleFor(x => x.PageSize).InclusiveBetween(1, 1000).WithMessage("يجب أن يكون حجم الصفحة بين 1 و1000.")
                .Unless(x => allowUnpaged && x.PageSize == -1);
        }
    }
}
