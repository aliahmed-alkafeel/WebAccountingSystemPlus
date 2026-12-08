using FluentValidation;
using WebAccountingSystem.Server.DTOs.BillDTOs;
using WebAccountingSystem.Server.Validators.Shared;

namespace WebAccountingSystem.Server.Validators.Bills
{
    public sealed class BillFilterValidator : AbstractValidator<BillFilterDto>
    {
        public BillFilterValidator()
        {
            Include(new PagedFilterValidator());

            RuleFor(x => x.BillType).Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("لا يمكن أن يكون نوع الفاتورة فارغاً عند استخدامه للتصفية.")
                .MaximumLength(10).WithMessage("لا يمكن أن يتجاوز نوع الفاتورة 10 أحرف.")
                .When(x => x.BillType is not null);

            RuleFor(x => x.ToDate)
                .Must((filter, toDate) => toDate?.Date >= filter.FromDate?.Date)
                .WithMessage("يجب أن يكون تاريخ النهاية في نفس يوم تاريخ البداية أو بعده.")
                .When(filter => filter.FromDate.HasValue && filter.ToDate.HasValue);
        }
    }
}
