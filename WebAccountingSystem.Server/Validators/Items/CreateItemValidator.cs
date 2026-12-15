using AccountingSystem.DTOs;
using FluentValidation;
using WebAccountingSystem.Server.Validators.Shared;

namespace WebAccountingSystem.Server.Validators.Items
{
    public sealed class CreateItemValidator : AbstractValidator<CreateItemDto>
    {
        public CreateItemValidator()
        {
            Include(new CommandValidator<CreateItemDto>(x => x.Notes));

            RuleFor(x => x.CategoryGuid).NotEmpty().WithMessage("معرّف التصنيف مطلوب.");

            RuleFor(x => x.Name).Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("اسم المادة مطلوب.")
                .MaximumLength(200).WithMessage("لا يمكن أن يتجاوز اسم المادة 200 حرفاً.");

            RuleFor(x => x.Barcode).Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("الباركود مطلوب.")
                .MaximumLength(200).WithMessage("لا يمكن أن يتجاوز الباركود 200 حرف.");

            RuleFor(x => x.Price).Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("سعر المادة مطلوب.")
                .GreaterThanOrEqualTo(0m).WithMessage("لا يمكن أن يكون سعر المادة سالباً.")
                .PrecisionScale(18, 2, ignoreTrailingZeros: true).WithMessage("يجب ألا يتجاوز سعر المادة 16 رقماً قبل الفاصلة ورقمين بعدها.");
        }
    }
}
