using AccountingSystem.DTOs;
using FluentValidation;
using WebAccountingSystem.Server.Validators.Shared;

namespace WebAccountingSystem.Server.Validators.Categories
{
    public sealed class UpdateCategoryValidator : AbstractValidator<UpdateCategoryDto>
    {
        public UpdateCategoryValidator()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("معرّف التصنيف مطلوب.");

            Include(new CommandValidator());

            RuleFor(x => x.Name).Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("اسم التصنيف مطلوب.")
                .MaximumLength(200).WithMessage("لا يمكن أن يتجاوز اسم التصنيف 200 حرفاً.");
        }
    }
}
