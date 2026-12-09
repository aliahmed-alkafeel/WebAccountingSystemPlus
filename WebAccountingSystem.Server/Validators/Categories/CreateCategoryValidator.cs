using AccountingSystem.DTOs;
using FluentValidation;
using WebAccountingSystem.Server.Validators.Shared;

namespace WebAccountingSystem.Server.Validators.Categories
{
    public sealed class CreateCategoryValidator : AbstractValidator<CreateCategoryDto>
    {
        public CreateCategoryValidator()
        {
            Include(new CommandValidator<CreateCategoryDto>(x => x.Notes));

            RuleFor(x => x.Name).Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("اسم التصنيف مطلوب.")
                .MaximumLength(200).WithMessage("لا يمكن أن يتجاوز اسم التصنيف 200 حرفاً.");
        }
    }
}
