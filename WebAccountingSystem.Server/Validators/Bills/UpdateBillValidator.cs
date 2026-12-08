using AccountingSystem.DTOs;
using AccountingSystem.Entities;
using FluentValidation;
using WebAccountingSystem.Server.Validators.BillItems;
using WebAccountingSystem.Server.Validators.Shared;

namespace WebAccountingSystem.Server.Validators.Bills
{
    public sealed class UpdateBillValidator : AbstractValidator<UpdateBillDto>
    {
        public UpdateBillValidator()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("معرّف الفاتورة مطلوب.");

            RuleFor(x => x.BillNumber).GreaterThan(0).WithMessage("يجب أن يكون رقم الفاتورة أكبر من صفر.");

            Include(new CommandValidator());

            RuleFor(x => x.BillType).Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("نوع الفاتورة مطلوب.")
                .Must(value => BillType.All.Contains(value)).WithMessage("نوع الفاتورة غير صالح.");

            RuleFor(x => x.AccountTreeGuid).NotEmpty().WithMessage("معرّف الحساب مطلوب.");

            RuleFor(x => x.CurrencyGuid).NotEmpty().WithMessage("معرّف العملة مطلوب.");

            RuleFor(x => x.Date).NotEmpty().WithMessage("تاريخ الفاتورة مطلوب.");

            RuleFor(x => x.CurrencyEqualValue).Cascade(CascadeMode.Stop)
                .GreaterThan(0m).WithMessage("يجب أن يكون سعر الصرف أكبر من صفر.")
                .PrecisionScale(18, 6, ignoreTrailingZeros: true).WithMessage("يجب ألا يتجاوز سعر الصرف 12 رقماً قبل الفاصلة و6 أرقام بعدها.");

            RuleFor(x => x.BillItems).NotNull().WithMessage("قائمة بنود الفاتورة مطلوبة.");

            RuleFor(x => x.BillItems).Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("قائمة بنود الفاتورة مطلوبة.")
                .Must(items => items
                    .Where(item => item is not null && item.Id != Guid.Empty)
                    .GroupBy(item => item.Id)
                    .All(group => group.Count() == 1))
                .WithMessage("لا يمكن تكرار معرّف بند محفوظ في الفاتورة.");

            RuleForEach(x => x.BillItems).Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("بيانات بنود الفاتورة مطلوبة لكل عنصر.")
                .ChildRules(UpdateBillItemRules.Configure);
        }
    }
}
