using AccountingSystem.DTOs;
using FluentValidation;
using WebAccountingSystem.Server.Validators.Shared;

namespace WebAccountingSystem.Server.Validators.BillItems
{
    public sealed class UpdateBillItemValidator : AbstractValidator<UpdateBillItemDto>
    {
        public UpdateBillItemValidator()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("معرّف بند الفاتورة مطلوب.");

            RuleFor(x => x.BillGuid).NotEmpty().WithMessage("معرّف الفاتورة مطلوب.");

            Include(new CommandValidator<UpdateBillItemDto>(x => x.Notes));

            RuleFor(x => x.ItemGuid).NotEmpty().WithMessage("معرّف المادة مطلوب.");

            RuleFor(x => x.Qty).GreaterThan(0).WithMessage("يجب أن تكون الكمية أكبر من صفر.");

            RuleFor(x => x.Price).Cascade(CascadeMode.Stop)
                .GreaterThanOrEqualTo(0m).WithMessage("لا يمكن أن يكون سعر البند سالباً.")
                .PrecisionScale(18, 2, ignoreTrailingZeros: true).WithMessage("يجب ألا يتجاوز سعر البند 16 رقماً قبل الفاصلة ورقمين بعدها.");
        }
    }
}
