using AccountingSystem.DTOs;
using FluentValidation;
using WebAccountingSystem.Server.Validators.Shared;

namespace WebAccountingSystem.Server.Validators.BillItems
{
    internal static class CreateBillItemRules
    {
        public static void Configure(InlineValidator<CreateBillItemDto> rules)
        {

            rules.Include(new CommandValidator<CreateBillItemDto>(x => x.Notes));

        rules.RuleFor(x => x.ItemGuid).NotEmpty().WithMessage("معرّف المادة مطلوب.");

        rules.RuleFor(x => x.Qty).GreaterThan(0).WithMessage("يجب أن تكون الكمية أكبر من صفر.");

        rules.RuleFor(x => x.Price).Cascade(CascadeMode.Stop)
                .GreaterThanOrEqualTo(0m).WithMessage("لا يمكن أن يكون سعر البند سالباً.")
                .PrecisionScale(18, 2, ignoreTrailingZeros: true).WithMessage("يجب ألا يتجاوز سعر البند 16 رقماً قبل الفاصلة ورقمين بعدها.");
        }
    }
}
