using AccountingSystem.DTOs;
using FluentValidation;
using WebAccountingSystem.Server.Validators.Shared;

namespace WebAccountingSystem.Server.Validators.Currencies
{
    public sealed class CreateCurrencyValidator : AbstractValidator<CreateCurrencyDto>
    {
        public CreateCurrencyValidator()
        {
            Include(new CommandValidator<CreateCurrencyDto>(x => x.Notes));

            RuleFor(x => x.CurrencyName).Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("اسم العملة مطلوب.")
                .MaximumLength(50).WithMessage("لا يمكن أن يتجاوز اسم العملة 50 حرفاً.");

            RuleFor(x => x.CurrencySymbol).Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("رمز العملة مطلوب.")
                .MaximumLength(10).WithMessage("لا يمكن أن يتجاوز رمز العملة 10 أحرف.");

            RuleFor(x => x.CurrencyEqual).Cascade(CascadeMode.Stop)
                .GreaterThan(0m).WithMessage("يجب أن يكون معامل تحويل العملة أكبر من صفر.")
                .PrecisionScale(18, 6, ignoreTrailingZeros: true).WithMessage("يجب ألا يتجاوز معامل تحويل العملة 12 رقماً قبل الفاصلة و6 أرقام بعدها.")
                .When(currency => !currency.IsMain);
        }
    }
}
