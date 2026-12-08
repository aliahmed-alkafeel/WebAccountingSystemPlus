using AccountingSystem.DTOs;
using AccountingSystem.Entities;
using FluentValidation;
using WebAccountingSystem.Server.Validators.Shared;

namespace WebAccountingSystem.Server.Validators.Vouchers
{
    public sealed class UpdateVoucherValidator : AbstractValidator<UpdateVoucherDto>
    {
        public UpdateVoucherValidator()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("معرّف السند مطلوب.");

            RuleFor(x => x.VoucherNumber).Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("رقم السند مطلوب.")
                .MaximumLength(50).WithMessage("لا يمكن أن يتجاوز رقم السند 50 حرفاً.");

            Include(new CommandValidator());

            RuleFor(x => x.VoucherType).Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("نوع السند مطلوب.")
                .Must(value => VoucherType.All.Contains(value)).WithMessage("نوع السند غير صالح.");

            RuleFor(x => x.CurrencyGuid).NotEmpty().WithMessage("معرّف العملة مطلوب.");

            RuleFor(x => x.AccountTreeGuid).Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("معرّف الحساب مطلوب.")
                .NotEqual(Guid.Empty).WithMessage("معرّف الحساب غير صالح.");

            RuleFor(x => x.Amount).Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("مبلغ السند مطلوب.")
                .GreaterThan(0).WithMessage("يجب أن يكون مبلغ السند أكبر من صفر.");

            RuleFor(x => x.CurrencyEqualValue).Cascade(CascadeMode.Stop)
                .GreaterThan(0m).WithMessage("يجب أن يكون سعر الصرف أكبر من صفر.")
                .PrecisionScale(18, 6, ignoreTrailingZeros: true).WithMessage("يجب ألا يتجاوز سعر الصرف 12 رقماً قبل الفاصلة و6 أرقام بعدها.");

            RuleFor(x => x.Date).NotEmpty().WithMessage("تاريخ السند مطلوب.");
        }
    }
}
