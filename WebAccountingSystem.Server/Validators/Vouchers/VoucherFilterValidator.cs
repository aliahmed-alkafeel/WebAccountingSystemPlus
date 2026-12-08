using FluentValidation;
using WebAccountingSystem.Server.DTOs.VouchersDTOs;
using WebAccountingSystem.Server.Validators.Shared;

namespace WebAccountingSystem.Server.Validators.Vouchers
{
    public sealed class VoucherFilterValidator : AbstractValidator<VoucherFilterDto>
    {
        public VoucherFilterValidator()
        {
            Include(new PagedFilterValidator());

            RuleFor(x => x.VoucherType).Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("لا يمكن أن يكون نوع السند فارغاً عند استخدامه للتصفية.")
                .MaximumLength(20).WithMessage("لا يمكن أن يتجاوز نوع السند 20 حرفاً.")
                .When(x => x.VoucherType is not null);

            RuleFor(x => x.ToDate)
                .Must((filter, toDate) => toDate?.Date >= filter.FromDate?.Date)
                .WithMessage("يجب أن يكون تاريخ النهاية في نفس يوم تاريخ البداية أو بعده.")
                .When(filter => filter.FromDate.HasValue && filter.ToDate.HasValue);

            RuleFor(x => x.MinAmount).GreaterThanOrEqualTo(0).WithMessage("لا يمكن أن يكون الحد الأدنى للمبلغ سالباً.");
        }
    }
}
